using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AmirsShop.Data;
using AmirsShop.Models;

namespace AmirsShop.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrderController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_db.Orders.ToList());
    }

    [HttpPost]
    public IActionResult Create(Order order)
    {
        _db.Orders.Add(order);

        _db.SaveChanges();

        return Ok(order);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var order = _db.Orders.FirstOrDefault(x => x.Id == id);

        if (order == null)
            return NotFound();

        _db.Orders.Remove(order);

        _db.SaveChanges();

        return Ok();
    }
}