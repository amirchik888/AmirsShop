using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmirsShop.Data;
using AmirsShop.Models;

namespace AmirsShop.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/products
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_db.Products.ToList());
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _db.Products.FirstOrDefault(x => x.Id == id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public IActionResult Create(Product product)
    {
        _db.Products.Add(product);

        _db.SaveChanges();

        return Ok(product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public IActionResult Update(int id, Product updatedProduct)
    {
        var product = _db.Products.FirstOrDefault(x => x.Id == id);

        if (product == null)
            return NotFound();

        product.Name = updatedProduct.Name;
        product.Description = updatedProduct.Description;
        product.Price = updatedProduct.Price;

        _db.SaveChanges();

        return Ok(product);
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _db.Products.FirstOrDefault(x => x.Id == id);

        if (product == null)
            return NotFound();

        _db.Products.Remove(product);

        _db.SaveChanges();

        return Ok(new
        {
            message = "Deleted"
        });
    }

    // GET: api/products/search?q=laptop
    [HttpGet("search")]
    public IActionResult Search(string q)
    {
        var sql =
            $"SELECT * FROM Products WHERE Name LIKE '%{q}%'";

        var result =
            _db.Products
               .FromSqlRaw(sql)
               .ToList();

        return Ok(result);
    }
}