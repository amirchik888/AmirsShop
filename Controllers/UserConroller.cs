using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AmirsShop.Data;

namespace AmirsShop.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/users/1
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = _db.Users.FirstOrDefault(x => x.Id == id);

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    // PUT api/users/1/balance
    [HttpPut("{id}/balance")]
    public IActionResult ChangeBalance(int id, decimal balance)
    {
        var user = _db.Users.FirstOrDefault(x => x.Id == id);

        if (user == null)
            return NotFound();

        user.Balance = balance;

        _db.SaveChanges();

        return Ok(user);
    }
}