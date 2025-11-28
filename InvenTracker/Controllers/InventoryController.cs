using InvenTracker.Data;
using InvenTracker.DTO;
using InvenTracker.DTOs;
using InvenTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace InvenTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.inventories
                .Select(i => new InventoryReadDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    SKU = i.SKU,
                    Quantity = i.Quantity,
                    MinStock = i.MinStock,
                    Category = i.Category,
                    Price = i.Price
                })
                .ToListAsync();
            return Ok(items);
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.inventories.FindAsync(id);
            if (item == null)
                return NotFound();

            var dto = new InventoryReadDto
            {
                Id = item.Id,
                Name = item.Name,
                SKU = item.SKU,
                Quantity = item.Quantity,
                MinStock = item.MinStock,
                Category = item.Category,
                Price = item.Price
            };
            return Ok(dto);
        }

        /*[Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(InventoryCreateDto dto)
        {
            var inventory = new Inventory
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Quantity = dto.Quantity,
                MinStock = dto.MinStock,
                Category = dto.Category,
                Price = dto.Price
            };

            await _context.inventories.AddAsync(inventory);
            await _context.SaveChangesAsync();

            var readDto = new InventoryReadDto
            {
                Id = inventory.Id,
                Name = inventory.Name,
                SKU = inventory.SKU,
                Quantity = inventory.Quantity,
                MinStock = inventory.MinStock,
                Category = inventory.Category,
                Price = inventory.Price
            };

            return CreatedAtAction(nameof(GetById), new { id = inventory.Id }, readDto);
        }*/


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(InventoryCreateDto dto)
        {
            string sku = dto.SKU;
            if (string.IsNullOrWhiteSpace(sku))
            {
                int maxSkuNumber = 0;
                var existingSkus = await _context.inventories
                    .Where(i => i.SKU.StartsWith("INV"))
                    .Select(i => i.SKU.Substring(3)) 
                    .ToListAsync();

                foreach (var s in existingSkus)
                {
                    if (int.TryParse(s, out int n))
                    {
                        if (n > maxSkuNumber)
                            maxSkuNumber = n;
                    }
                }

                sku = $"INV{(maxSkuNumber + 1).ToString("D6")}";
            }

            var inventory = new Inventory
            {
                Name = dto.Name,
                SKU = sku,
                Quantity = 0,
                MinStock = dto.MinStock,
                Category = dto.Category,
                Price = dto.Price
            };

            await _context.inventories.AddAsync(inventory);
            await _context.SaveChangesAsync();

            var readDto = new InventoryReadDto
            {
                Id = inventory.Id,
                Name = inventory.Name,
                SKU = inventory.SKU,
                Quantity = inventory.Quantity,
                MinStock = inventory.MinStock,
                Category = inventory.Category,
                Price = inventory.Price
            };

            return CreatedAtAction(nameof(GetById), new { id = inventory.Id }, readDto);
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InventoryUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest();
            var item = await _context.inventories.FindAsync(id);
            if (item == null)
                return NotFound();
            item.Name = dto.Name;
            item.Quantity = dto.Quantity;
            item.MinStock = dto.MinStock;
            item.Category = dto.Category;
            item.Price = dto.Price;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.inventories.FindAsync(id);
            if (item == null)
                return NotFound();

            _context.inventories.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [Authorize(Roles = "Admin,staff")]
        [HttpGet("lowstock")]
        public async Task<IActionResult> GetLowStock()
        {
            var items = await _context.inventories
                .Where(i => i.Quantity <= i.MinStock)
                .Select(i => new InventoryReadDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    SKU = i.SKU,
                    Quantity = i.Quantity,
                    MinStock = i.MinStock,
                    Category = i.Category,
                    Price = i.Price
                })
                .ToListAsync();
            return Ok(items);
        }
        

    }
}
