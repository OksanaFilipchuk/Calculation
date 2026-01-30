using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace WebApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CommonSettingController : ControllerBase
{
    private readonly Context _context;

    public CommonSettingController(Context context)
    {
        _context = context;
    }

    // GET: api/CommonSetting
    [HttpGet]
    public async Task<ActionResult<CommonSettingModel>> GetCommonSettings()
    {
        var setting = await _context.CommonSettings.FirstOrDefaultAsync();

        if (setting == null)
            return NotFound();

        return setting;
    }

    // GET: api/CommonSetting/1
    [HttpGet("{id}")]
    public async Task<ActionResult<CommonSettingModel>> GetCommonSettingEntity(int id)
    {
        var commonSettingEntity = await _context.CommonSettings.FindAsync(id);

        if (commonSettingEntity == null)
        {
            return NotFound();
        }

        return commonSettingEntity;
    }

    // PUT: api/CommonSetting/5
    [HttpPut("{id}")]
    public async Task<ActionResult<CommonSettingModel>> PutCommonSettingEntity(int id, CommonSettingModel commonSettingEntity)
    {
        if (id != commonSettingEntity.Id)
        {
            return BadRequest();
        }

        _context.Entry(commonSettingEntity).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CommonSettingEntityExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return commonSettingEntity;
    }

    private bool CommonSettingEntityExists(int id)
    {
        return _context.CommonSettings.Any(e => e.Id == id);
    }
}
