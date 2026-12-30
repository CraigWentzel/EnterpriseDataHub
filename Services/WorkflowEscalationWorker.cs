using EnterpriseDataHub.Data;
using EnterpriseDataHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Services
{
    public class WorkflowEscalationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<WorkflowEscalationWorker> _logger;

        public WorkflowEscalationWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<WorkflowEscalationWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("WorkflowEscalationWorker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndEscalateOverdueWorkflowsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while checking overdue workflows.");
                }

                // Runs every 1 minute
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }

        private async Task CheckAndEscalateOverdueWorkflowsAsync(CancellationToken stoppingToken)
        {
            using IServiceScope scope = _scopeFactory.CreateScope();
            EnterpriseDataHubDbContext context = scope.ServiceProvider
                .GetRequiredService<EnterpriseDataHubDbContext>();

            DateTime now = DateTime.UtcNow;

            List<WorkflowInstance> pendingInstances = await context.WorkflowInstances
                .Include(i => i.CurrentStage)
                .Where(i => i.Status == "Pending" && i.CurrentStage != null)
                .ToListAsync(stoppingToken);

            int escalatedCount = 0;

            foreach (WorkflowInstance instance in pendingInstances)
            {
                int allowedHours = instance.CurrentStage!.EscalationHours;
                DateTime deadline = instance.LastUpdatedDate.AddHours(allowedHours);

                if (now > deadline)
                {
                    instance.Status = "Escalated";
                    instance.LastUpdatedDate = now;

                    WorkflowActionLog log = new WorkflowActionLog
                    {
                        WorkflowInstanceID = instance.WorkflowInstanceID,
                        WorkflowStageID = instance.CurrentStageID,
                        ActionBy = "System Escalation Worker",
                        Action = "Escalated",
                        Comments = $"SLA breached ({allowedHours}h exceeded at {instance.CurrentStage.StageName}).",
                        ActionDate = now
                    };

                    context.WorkflowActionLogs.Add(log);
                    escalatedCount++;
                }
            }

            if (escalatedCount > 0)
            {
                await context.SaveChangesAsync(stoppingToken);
                _logger.LogWarning("Escalated {Count} overdue workflow(s).", escalatedCount);
            }
        }
    }
}
