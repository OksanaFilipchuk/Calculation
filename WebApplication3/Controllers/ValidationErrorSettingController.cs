using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace WebApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ValidationErrorSettingController : ControllerBase
{
    private readonly Context _context;

    public ValidationErrorSettingController(Context context)
    {
        _context = context;
    }

    // GET: api/ValidationErrorSetting
    [HttpGet]
    public async Task<ActionResult<ValidationErrorSettingEntity>> GetValidationErrorSettings()
    {
        var setting = await _context.ValidationErrorSettings.FirstOrDefaultAsync();

        if (setting == null)
            return NotFound();

        return setting;
    }

    // PUT: api/ValidationErrorSettingEntities/1
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutValidationErrorSetting(int id, ValidationErrorSettingEntity ValidationErrorSetting)
    {
        if (id != ValidationErrorSetting.Id)
        {
            return BadRequest();
        }

        _context.Entry(ValidationErrorSetting).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ValidationErrorSettingExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }



    private bool ValidationErrorSettingExists(int id)
    {
        return _context.ValidationErrorSettings.Any(e => e.Id == id);
    }
}
