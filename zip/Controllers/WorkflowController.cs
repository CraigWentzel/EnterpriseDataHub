using EnterpriseDataHub.DTOs;
using EnterpriseDataHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDataHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkflowsController : ControllerBase
    {
        private readonly WorkflowEngineService _workflowService;

        public WorkflowsController(WorkflowEngineService workflowService)
        {
            _workflowService = workflowService;
        }

        // POST: api/workflows/submit
        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] SubmitWorkflowRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (bool success, string message, int? instanceId, List<string> routeStages) =
                await _workflowService.SubmitWorkflowAsync(request);

            if (!success)
            {
                return BadRequest(new { message });
            }

            return Ok(new
            {
                message,
                workflowInstanceID = instanceId,
                calculatedApprovalRoute = routeStages
            });
        }

        // POST: api/workflows/1/approve
        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id, [FromBody] WorkflowDecisionRequest request)
        {
            (bool success, string message) = await _workflowService.ApproveStageAsync(id, request);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        // POST: api/workflows/1/reject
        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id, [FromBody] WorkflowDecisionRequest request)
        {
            (bool success, string message) = await _workflowService.RejectStageAsync(id, request);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        // GET: api/workflows/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            object dashboard = await _workflowService.GetDashboardSummaryAsync();
            return Ok(dashboard);
        }
    }
}
