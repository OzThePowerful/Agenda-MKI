namespace AgendaMark1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgendaMark1.Data; 
using AgendaMark1.Models;
using System.Reflection.Metadata.Ecma335;

[Route("api/[controller]")]
[ApiController]
public class CitasController: ControllerBase
{
    private readonly AgendaContext_context;
    public CitasController(AgendaContext context)
    {
        _context = context;
    
    }
    
[HttpGet]
public async Task<ActionResult<IEnumerable<Cita>>> GetCitas(
    {
                    return await _context.Citas.ToListAsync();
    }

[HttpGet("{id}")]
public async Task<ActionResult<Cita>> GetCita(int id)
    {
        var cita = await _context.Citas.FindAsync(id);
        if (cita == null)
        {
            return NotFound();
        }
return cita;
    }    

    [HttpPost]
    public async Task<ActionResult<Cita>> PostCita(Cita cita)
    {
        _context.Citas.Add(cita);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCita), new {id = cita.Id}, cita);

    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCita (int id)
    {
        var cita = await _context.Citas.FindAsync(id);
        if (cita == null)
        {
            return NotFound();
        }
_context.Citas.Remove(cita);
await _context.SaveChangesAsync();
    
return NoContent();
    }
}
