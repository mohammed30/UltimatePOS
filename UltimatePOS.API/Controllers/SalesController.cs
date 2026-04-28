using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UltimatePOS.Core.Entities;
using UltimatePOS.Infrastructure.Data;

namespace UltimatePOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SalesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Sale>> PostSale(Sale sale)
    {
        sale.SaleDate = DateTime.Now;
        
        // Calculate totals just in case
        sale.Subtotal = sale.SaleItems.Sum(si => si.Quantity * si.UnitPrice);
        sale.TotalAmount = sale.Subtotal - sale.Discount;

        _context.Sales.Add(sale);
        
        // Deduct stock
        foreach (var item in sale.SaleItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity -= item.Quantity;
            }
        }

        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, sale);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Sale>> GetSale(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.SaleItems)
            .ThenInclude(si => si.Product)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null) return NotFound();
        return sale;
    }
}
