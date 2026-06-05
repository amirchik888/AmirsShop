
using Microsoft.AspNetCore.Mvc;
using AmirsShop.Data;
using AmirsShop.Models;

namespace AmirsShop.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentController : ControllerBase
{
    private readonly AppDbContext _db;

    public CommentController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_db.Comments.ToList());
    }

    [HttpPost]
    public IActionResult Create(Comment comment)
    {
        _db.Comments.Add(comment);

        _db.SaveChanges();

        return Ok(comment);
    }
}