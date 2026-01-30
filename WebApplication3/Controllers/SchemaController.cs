using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace WebApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SchemaController : ControllerBase
{
    private readonly Context _context;

    public SchemaController(Context context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<SchemaModel>>> GetAllSchemas()
    {
        var schemas = await _context.Schemas
       .Include(s => s.CommonSetting)
       .ToListAsync();

        return schemas;
    }

    [HttpPost("new")]
    public async Task<IActionResult> CreateSchema([FromBody] SchemaModel schemaModel)
    {
        if (string.IsNullOrWhiteSpace(schemaModel.Name))
            return BadRequest("Name is required");
        var schema = new SchemaModel();
        schema.Name = schemaModel.Name;
        schema.isActive = schemaModel.isActive;
        schema.CommonSetting = schemaModel.CommonSetting;
        _context.Schemas.Add(schema);
        await _context.SaveChangesAsync();

        return Ok(schema);

    }

    [HttpPut("{id}")]
    public async Task<ActionResult<List<SchemaModel>>> UpdateSchema(int id, [FromBody] SchemaModel schemaModel)
    {
        var schemaToUpdate = await _context.Schemas.FindAsync(id);

        if (schemaToUpdate == null)
        {
            return NotFound();
        }

        schemaToUpdate.Name = schemaModel.Name;
        schemaToUpdate.isActive = schemaModel.isActive;


        await _context.SaveChangesAsync();

        return Ok(schemaToUpdate);
    }
}
