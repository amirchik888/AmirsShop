using Microsoft.AspNetCore.Mvc;
using AmirsShop.Data;
using AmirsShop.Models;

namespace AmirsShop.Controllers;

[ApiController]
[Route("api/files")]
public class FileController : ControllerBase
{
    private readonly AppDbContext _db;

    public FileController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null)
            return BadRequest();

        Directory.CreateDirectory("uploads");

        var path =
            Path.Combine("uploads", file.FileName);

        using var stream =
            new FileStream(path, FileMode.Create);

        await file.CopyToAsync(stream);

        var uploadedFile = new UploadedFile
        {
            FileName = file.FileName,
            Path = path
        };

        _db.Files.Add(uploadedFile);

        _db.SaveChanges();

        return Ok(uploadedFile);
    }

    [HttpGet]
    public IActionResult GetFiles()
    {
        return Ok(_db.Files.ToList());
    }
}