using Calculator.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Mappers;
using WebApplication.Models;

namespace WebApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ResultsController : ControllerBase
{
    private readonly Context _context;

    public ResultsController(Context context)
    {
        _context = context;
    }


    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] string expression)
    {

        var result = InputProcessor.Process(expression);
        var entity = ResultMapper.ToEntity(result);
        SaveToDB(entity);

        return Ok(result);
    }

    private async Task SaveToDB(ResultEntity result)
    {
        _context.Results.Add(result);
        await _context.SaveChangesAsync();
    }



    // GET: api/Results
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResultEntity>>> GetResults()
    {
        return await _context.Results.ToListAsync();
    }



    // GET: api/Results/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ResultEntity>> GetResult(int id)
    {
        var result = await _context.Results.FindAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return result;
    }

    // DELETE: api/Results/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteResult(int id)
    {
        var result = await _context.Results.FindAsync(id);
        if (result == null)
        {
            return NotFound();
        }

        _context.Results.Remove(result);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
