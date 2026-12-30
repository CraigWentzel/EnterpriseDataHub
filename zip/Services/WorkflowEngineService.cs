using EnterpriseDataHub.Data;
using EnterpriseDataHub.DTOs;
using EnterpriseDataHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Services
{
    public class WorkflowEngineService
    {
        private readonly EnterpriseDataHubDbContext _context;

        public WorkflowEngineService(EnterpriseDataHubDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message, int? InstanceID, List<string> RouteStages)>
            SubmitWorkflowAsync(SubmitWorkflowRequest request)
        {
            WorkflowDefinition? definition = await _context.WorkflowDefinitions
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.EntityType == request.EntityType && w.IsActive);

            if (definition == null)
            {
                return (false, $"No active workflow configured for '{request.EntityType}'.", null, new List<string>());
            }

            List<WorkflowStage> applicableStages = await _context.WorkflowStages
                .AsNoTracking()
                .Where(s => s.WorkflowDefinitionID == definition.WorkflowDefinitionID
                         && request.Amount >= s.MinAmountThreshold)
                .OrderBy(s => s.SequenceOrder)
                .ToListAsync();

            if (applicableStages.Count == 0)
            {
                return (false, "No approval stages match the submitted amount.", null, new List<string>());
            }

            WorkflowStage firstStage = applicableStages[0];

            WorkflowInstance instance = new WorkflowInstance
            {
                WorkflowDefinitionID = definition.WorkflowDefinitionID,
                ReferenceNumber = request.ReferenceNumber,
                Amount = request.Amount,
                SubmittedBy = request.SubmittedBy,
                CurrentStageID = firstStage.WorkflowStageID,
                Status = "Pending",
                SubmittedDate = DateTime.UtcNow,
                LastUpdatedDate = DateTime.UtcNow
            };

            _context.WorkflowInstances.Add(instance);
            await _context.SaveChangesAsync();

            WorkflowActionLog log = new WorkflowActionLog
            {
                WorkflowInstanceID = instance.WorkflowInstanceID,
                WorkflowStageID = firstStage.WorkflowStageID,
                ActionBy = request.SubmittedBy,
                Action = "Submitted",
                Comments = $"Submitted for R{request.Amount:N2}. Routed to {firstStage.ApproverRole}.",
                ActionDate = DateTime.UtcNow
            };

            _context.WorkflowActionLogs.Add(log);
            await _context.SaveChangesAsync();

            List<string> routeNames = applicableStages
                .Select(s => $"{s.SequenceOrder}. {s.ApproverRole} (Threshold >= R{s.MinAmountThreshold:N0})")
                .ToList();

            return (
                true,
                $"Workflow started. Currently awaiting: {firstStage.ApproverRole}.",
                instance.WorkflowInstanceID,
                routeNames
            );
        }

        public async Task<(bool Success, string Message)>
            ApproveStageAsync(int instanceId, WorkflowDecisionRequest request)
        {
            WorkflowInstance? instance = await _context.WorkflowInstances
                .Include(i => i.CurrentStage)
                .FirstOrDefaultAsync(i => i.WorkflowInstanceID == instanceId);

            if (instance == null)
            {
                return (false, "Workflow instance not found.");
            }

            if ((instance.Status != "Pending" && instance.Status != "Escalated") || instance.CurrentStage == null)
            {
                return (false, $"Cannot approve workflow in '{instance.Status}' status.");
            }

            WorkflowStage completedStage = instance.CurrentStage;

            WorkflowStage? nextStage = await _context.WorkflowStages
                .AsNoTracking()
                .Where(s => s.WorkflowDefinitionID == instance.WorkflowDefinitionID
                         && s.SequenceOrder > completedStage.SequenceOrder
                         && instance.Amount >= s.MinAmountThreshold)
                .OrderBy(s => s.SequenceOrder)
                .FirstOrDefaultAsync();

            WorkflowActionLog log = new WorkflowActionLog
            {
                WorkflowInstanceID = instance.WorkflowInstanceID,
                WorkflowStageID = completedStage.WorkflowStageID,
                ActionBy = request.ActionBy,
                Action = "Approved",
                Comments = request.Comments ?? $"Approved at {completedStage.StageName}",
                ActionDate = DateTime.UtcNow
            };
            _context.WorkflowActionLogs.Add(log);

            if (nextStage != null)
            {
                instance.CurrentStageID = nextStage.WorkflowStageID;
                instance.LastUpdatedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return (true, $"Approved by {completedStage.ApproverRole}. Moved to next stage: {nextStage.ApproverRole}.");
            }
            else
            {
                instance.CurrentStageID = null;
                instance.Status = "Approved";
                instance.LastUpdatedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return (true, $"Final approval completed by {completedStage.ApproverRole}. Workflow is now Approved.");
            }
        }

        public async Task<(bool Success, string Message)>
            RejectStageAsync(int instanceId, WorkflowDecisionRequest request)
        {
            WorkflowInstance? instance = await _context.WorkflowInstances
                .Include(i => i.CurrentStage)
                .FirstOrDefaultAsync(i => i.WorkflowInstanceID == instanceId);

            if (instance == null)
            {
                return (false, "Workflow instance not found.");
            }

            if ((instance.Status != "Pending" && instance.Status != "Escalated") || instance.CurrentStage == null)
            {
                return (false, $"Cannot approve workflow in '{instance.Status}' status.");
            }


            WorkflowStage rejectedStage = instance.CurrentStage;

            WorkflowActionLog log = new WorkflowActionLog
            {
                WorkflowInstanceID = instance.WorkflowInstanceID,
                WorkflowStageID = rejectedStage.WorkflowStageID,
                ActionBy = request.ActionBy,
                Action = "Rejected",
                Comments = request.Comments ?? $"Rejected at {rejectedStage.StageName}",
                ActionDate = DateTime.UtcNow
            };

            _context.WorkflowActionLogs.Add(log);

            instance.Status = "Rejected";
            instance.LastUpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return (true, $"Workflow rejected at {rejectedStage.ApproverRole} stage.");
        }

        public async Task<object> GetDashboardSummaryAsync()
        {
            List<WorkflowInstance> instances = await _context.WorkflowInstances
                .AsNoTracking()
                .Include(i => i.WorkflowDefinition)
                .Include(i => i.CurrentStage)
                .Include(i => i.ActionLogs)
                    .ThenInclude(l => l.WorkflowStage)
                .OrderByDescending(i => i.LastUpdatedDate)
                .ToListAsync();

            return new
            {
                Summary = new
                {
                    OutstandingCount = instances.Count(i => i.Status == "Pending"),
                    EscalatedCount = instances.Count(i => i.Status == "Escalated"),
                    ApprovedCount = instances.Count(i => i.Status == "Approved"),
                    RejectedCount = instances.Count(i => i.Status == "Rejected")
                },
                AllWorkflows = instances.Select(i => new
                {
                    i.WorkflowInstanceID,
                    WorkflowName = i.WorkflowDefinition.WorkflowName,
                    i.ReferenceNumber,
                    i.Amount,
                    i.SubmittedBy,
                    i.Status,
                    CurrentStage = i.CurrentStage != null ? i.CurrentStage.StageName : "Completed / Closed",
                    WhoNeedsToApprove = i.CurrentStage != null ? i.CurrentStage.ApproverRole : "-",
                    i.SubmittedDate,
                    i.LastUpdatedDate,
                    History = i.ActionLogs
                        .OrderBy(l => l.WorkflowActionLogID)
                        .Select(l => new
                        {
                            l.WorkflowActionLogID,
                            StageName = l.WorkflowStage != null ? l.WorkflowStage.StageName : "System",
                            l.ActionBy,
                            l.Action,
                            l.Comments,
                            l.ActionDate
                        })
                })
            };
        }
    }
}