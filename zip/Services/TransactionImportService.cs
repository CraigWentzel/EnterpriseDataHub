using EnterpriseDataHub.Data;
using EnterpriseDataHub.DTOs;
using EnterpriseDataHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Services
{
    public class TransactionImportService
    {
        private readonly EnterpriseDataHubDbContext _context;

        public TransactionImportService(EnterpriseDataHubDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message, int? TransactionID)>
            ImportTransactionAsync(ImportTransactionRequest request)
        {
            // Validate supplier
            bool supplierExists = await _context.Suppliers
                .AsNoTracking()
                .AnyAsync(s => s.SupplierID == request.SupplierID);

            if (!supplierExists)
            {
                return (false, "Supplier does not exist", null);
            }

            // Validate transaction reference
            if (string.IsNullOrWhiteSpace(request.TransactionReference))
            {
                return (false, "Transaction reference is required", null);
            }

            // Validate amount
            if (request.Amount <= 0)
            {
                return (false, "Transaction amount must be greater than zero", null);
            }

            // Validate transaction date
            if (request.TransactionDate == default)
            {
                return (false, "Transaction date is required", null);
            }

            // Check for duplicate transaction
            bool duplicateExists = await _context.SupplierTransactions
                .AsNoTracking()
                .AnyAsync(t =>
                    t.SupplierID == request.SupplierID &&
                    t.TransactionReference == request.TransactionReference);

            if (duplicateExists)
            {
                return (false, "Duplicate transaction reference", null);
            }

            // Create transaction
            SupplierTransaction transaction = new SupplierTransaction
            {
                SupplierID = request.SupplierID,
                TransactionReference = request.TransactionReference,
                Amount = request.Amount,
                TransactionDate = request.TransactionDate,
                ProcessingStatus = "Processed",
                CreatedDate = DateTime.UtcNow
            };

            _context.SupplierTransactions.Add(transaction);

            await _context.SaveChangesAsync();

            return (
                true,
                "Transaction imported successfully",
                transaction.SupplierTransactionID
            );
        }
    }
}