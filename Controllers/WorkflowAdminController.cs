using EnterpriseDataHub.Data;
using EnterpriseDataHub.DTOs;
using EnterpriseDataHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Controllers
{
    [ApiController]
    [Route("api/workflow-admin")]
    public class WorkflowAdminController : ControllerBase
    {
        private readonly EnterpriseDataHubDbContext _context;

        public WorkflowAdminController(EnterpriseDataHubDbContext context)
        {
            _context = context;
        }

        // GET: api/workflow-admin/definitions
        [HttpGet("definitions")]
        public async Task<IActionResult> GetDefinitions()
        {
            var definitions = await _context.WorkflowDefinitions
                .AsNoTracking()
                .Select(d => new
                {
                    d.WorkflowDefinitionID,
                    d.WorkflowName,
                    d.EntityType,
                    d.IsActive,
                    Stages = d.Stages
                        .OrderBy(s => s.SequenceOrder)
                        .Select(s => new
                        {
                            s.WorkflowStageID,
                            s.SequenceOrder,
                            s.StageName,
                            s.ApproverRole,
                            s.MinAmountThreshold,
                            s.EscalationHours
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(definitions);
        }

        // POST: api/workflow-admin/definitions
        [HttpPost("definitions")]
        public async Task<IActionResult> CreateDefinition([FromBody] CreateWorkflowDefinitionRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            WorkflowDefinition definition = new WorkflowDefinition
            {
                WorkflowName = request.WorkflowName,
                EntityType = request.EntityType,
                IsActive = request.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.WorkflowDefinitions.Add(definition);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Workflow definition created.",
                definition.WorkflowDefinitionID,
                definition.WorkflowName,
                definition.EntityType
            });
        }

        // POST: api/workflow-admin/stages
        [HttpPost("stages")]
        public async Task<IActionResult> AddStage([FromBody] UpsertWorkflowStageRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool definitionExists = await _context.WorkflowDefinitions
                .AnyAsync(d => d.WorkflowDefinitionID == request.WorkflowDefinitionID);

            if (!definitionExists)
                return NotFound(new { message = "Workflow definition not found." });

            WorkflowStage stage = new WorkflowStage
            {
                WorkflowDefinitionID = request.WorkflowDefinitionID,
                SequenceOrder = request.SequenceOrder,
                StageName = request.StageName,
                ApproverRole = request.ApproverRole,
                MinAmountThreshold = request.MinAmountThreshold,
                EscalationHours = request.EscalationHours
            };

            _context.WorkflowStages.Add(stage);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Workflow stage added.",
                stage.WorkflowStageID,
                stage.StageName,
                stage.MinAmountThreshold
            });
        }
    }
}
