
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceApi.Data;
using ServiceApi.Models;

namespace ServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController(AppDbContext db) : ControllerBase
{
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new
        {
            status = "healthy",
            service = "Infrastructure Service Portal API",
            timestamp = DateTime.UtcNow
        });

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Services.OrderBy(s => s.Id).ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var service = await db.Services.FindAsync(id);
        return service is null ? NotFound() : Ok(service);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Service service)
    {
        service.Id = 0;
        service.UpdatedAt = DateTime.UtcNow;
        db.Services.Add(service);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = service.Id }, service);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var service = await db.Services.FindAsync(id);
        if (service is null) return NotFound();

        service.Status = status;
        service.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(service);
    }
}
