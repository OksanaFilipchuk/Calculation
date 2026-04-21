using DTOs.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Extentions;
using WebApplication.Models;

namespace WebApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SessionController : ControllerBase
{

    private readonly Context _context;

    public SessionController(Context context)
    {
        _context = context;
    }

    [HttpPost("new")]

    public async Task<IActionResult> CreateNewSession([FromBody] NewSessionDTO newSession)
    {
        if (string.IsNullOrWhiteSpace(newSession.Name))
            return BadRequest("Session Name is required");

        var session = new SessionModel();
        session.Name = newSession.Name;
        _context.Sessions.Add(session);
        try
        {
            await _context.SaveChangesAsync();
            return Ok(session.ToSessionDTO());

        }
        catch (Exception e)
        {

            return BadRequest(e.Message);

        }
    }
        
        

    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteSession(Guid id)
    {
        var session = await _context.Sessions
            .Include(s => s.Computations)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session == null)
        {
            return NotFound();
        }


        _context.ComputationResults.RemoveRange(session.Computations);
        _context.Sessions.Remove(session);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SessionDTO>> UpdateSession(Guid id, [FromBody] NewSessionDTO newSession)
    {

        var session = await _context.Sessions
.FirstOrDefaultAsync(s => s.Id == id);
        if (session == null)
        {
            return NotFound();
        }
        session.Name = newSession.Name;
        await _context.SaveChangesAsync();

        var dto = session.ToSessionDTO();
        return dto;
    }
}


