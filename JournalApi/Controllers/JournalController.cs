using JournalApi.Data;
using JournalApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JournalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JournalController(JournalDbContext db) : ControllerBase
{
    // GET /api/journal?search=foo
    [HttpGet]
    public async Task<IEnumerable<JournalEntry>> GetAll([FromQuery] string? search)
    {
        var query = db.Entries.OrderByDescending(e => e.Created).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Title.Contains(search) || e.Note.Contains(search));
        return await query.ToListAsync();
    }

    // GET /api/journal/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<JournalEntry>> GetById(int id)
    {
        var entry = await db.Entries.FindAsync(id);
        return entry is null ? NotFound() : Ok(entry);
    }

    // POST /api/journal
    [HttpPost]
    public async Task<ActionResult<JournalEntry>> Create([FromBody] JournalEntry entry)
    {
        entry.Id = 0; // let DB assign
        entry.Created = DateTime.UtcNow;
        db.Entries.Add(entry);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    // PUT /api/journal/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] JournalEntry entry)
    {
        if (id != entry.Id) return BadRequest();
        db.Entry(entry).State = EntityState.Modified;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await db.Entries.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    // DELETE /api/journal/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await db.Entries.FindAsync(id);
        if (entry is null) return NotFound();
        db.Entries.Remove(entry);
        await db.SaveChangesAsync();
        return NoContent();
    }
}