using InvenTracker.Data;
using InvenTracker.DTO;
using InvenTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace InvenTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public TransactionController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _context.transactions
                .Include(t => t.Inventory)
                .OrderByDescending(t => t.Date)
                .Select(t => new TransactionReadDto
                {
                    Id = t.Id,
                    ProductName = t.Inventory.Name,
                    Category = t.Inventory.Category,
                    Type = t.Type,
                    Quantity = t.Quantity,
                    Staff = t.Staff,
                    Remarks = t.Remarks,
                    Date = t.Date
                })
                .ToListAsync();
            return Ok(transactions);
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var t = await _context.transactions.FirstOrDefaultAsync(x => x.Id == id);
            var x = await _context.inventories.FirstOrDefaultAsync(x => x.Id == t.InventoryId);
            if (t == null)
                return NotFound();
            var dto = new TransactionReadDto
            {
                Id = t.Id,
                ProductName = x.Name,
                Category = x.Category,
                Type = t.Type,
                Quantity = t.Quantity,
                Staff = t.Staff,
                Remarks = t.Remarks,
                Date = t.Date
            };
            return Ok(dto);
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpPost]
        public async Task<IActionResult> Create(TransactionCreateDto dto)
        {
            var username = User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
            var inventory = await _context.inventories.FindAsync(dto.InventoryId);
            if (inventory == null)
                return NotFound("Inventory item not found");

            if (dto.Type == "OUT" && inventory.Quantity < dto.Quantity)
                return BadRequest("Insufficient stock");

            if (dto.Type == "IN")
                inventory.Quantity += dto.Quantity;
            else
                inventory.Quantity -= dto.Quantity;
            
            var transaction = new Models.Transaction
            {
                InventoryId = dto.InventoryId,
                Type = dto.Type,
                Quantity = dto.Quantity,
                Staff = username,
                Remarks = dto.Remarks,
                Date = DateTime.Now
            };
            await _context.transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
            var readDto = new TransactionReadDto
            {
                Id = transaction.Id,
                ProductName = inventory.Name,
                Category = inventory.Category,
                Type = transaction.Type,
                Quantity = transaction.Quantity,
                Staff = transaction.Staff,
                Remarks = transaction.Remarks,
                Date = transaction.Date
            };
            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, readDto);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _context.transactions.FindAsync(id);
            if (transaction == null)
                return NotFound();

            _context.transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
