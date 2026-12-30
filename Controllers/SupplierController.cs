using EnterpriseDataHub.Data;
using EnterpriseDataHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseDataHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly EnterpriseDataHubDbContext _context;

        public SuppliersController(EnterpriseDataHubDbContext context)
        {
            _context = context;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers()
        {
            List<Supplier> suppliers = await _context.Suppliers
                .AsNoTracking()
                .OrderBy(s => s.SupplierName)
                .ToListAsync();

            return Ok(suppliers);
        }

        // GET: api/suppliers/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Supplier>> GetSupplier(int id)
        {
            Supplier? supplier = await _context.Suppliers
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SupplierID == id);

            if (supplier == null)
            {
                return NotFound();
            }

            return Ok(supplier);
        }

        // POST: api/suppliers
        [HttpPost]
        public async Task<ActionResult<Supplier>> CreateSupplier(Supplier supplier)
        {
            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
            {
                return BadRequest(new
                {
                    message = "Supplier name is required"
                });
            }

            if (string.IsNullOrWhiteSpace(supplier.SupplierCode))
            {
                return BadRequest(new
                {
                    message = "Supplier code is required"
                });
            }

            bool exists = await _context.Suppliers
                .AnyAsync(s => s.SupplierCode == supplier.SupplierCode);

            if (exists)
            {
                return Conflict(new
                {
                    message = "Supplier code already exists"
                });
            }

            supplier.SupplierID = 0;
            supplier.CreatedDate = DateTime.UtcNow;

            _context.Suppliers.Add(supplier);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetSupplier),
                new { id = supplier.SupplierID },
                supplier);
        }
    }
}
