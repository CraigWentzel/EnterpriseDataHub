using EnterpriseDataHub.DTOs;
using EnterpriseDataHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDataHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly TransactionImportService _importService;

        public TransactionsController(TransactionImportService importService)
        {
            _importService = importService;
        }

        // POST: api/transactions/import
        [HttpPost("import")]
        public async Task<IActionResult> ImportTransaction(
            [FromBody] ImportTransactionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (bool success, string message, int? transactionID) =
                await _importService.ImportTransactionAsync(request);

            if (!success)
            {
                return BadRequest(new
                {
                    message
                });
            }

            return Ok(new
            {
                message,
                transactionID
            });
        }
    }
}