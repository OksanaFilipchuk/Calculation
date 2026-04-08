using AutoMapper;
using Calculator.Logic;
using DTOs.DTO;
using Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Extentions;
using WebApplication.Models;

namespace WebApplication.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ComputationController : ControllerBase
{
    private readonly Context _context;
    private readonly IMapper _mapper;

    public ComputationController(Context context, IMapper mapper)
    {
        _mapper = mapper;
        _context = context;
    }


    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] NewCalculationDTO newCalculation)
    {
        var FSLogger = new FileStreamLogger();
        if (string.IsNullOrWhiteSpace(newCalculation.Expression)) {
            FSLogger.Error("ComputationController: calculate -  Expression is required");
            return BadRequest("Expression is required");
        }

        var result = InputProcessor.Process(newCalculation.Expression);
        ComputationModel entityComputation;

        SessionModel session;

        if (string.IsNullOrWhiteSpace(newCalculation.SessionId))
        {
            FSLogger.Info("ComputationController: calculate -  Empty SessionIdprovided");
            session = new SessionModel();
            if (!string.IsNullOrWhiteSpace(newCalculation.SessionName))
            {
                var isSessionWithName = await _context.Sessions.AnyAsync(s => s.Name == newCalculation.SessionName);
                if (isSessionWithName)
                {
                    FSLogger.Error("ComputationController: calculate - Session with the provided name already exists");
                    return BadRequest("Session with the provided name already exists");
                }
            }

            var numbers = await _context.Sessions
                .Where(s => s.Name.StartsWith("Session"))
                .Select(s => s.Name)
                .ToListAsync();

            var maxNumber = numbers
                .Select(n => int.TryParse(n.Substring(7), out var v) ? v : 0)
                .DefaultIfEmpty(0)
                .Max();

            session.Name = string.IsNullOrWhiteSpace(newCalculation.SessionName) ? $"Session{maxNumber + 1}" : newCalculation.SessionName.Trim();

            entityComputation = result.ToComputationModel(session.Id);

            session.Computations.Add(entityComputation);
            session.NextPosition += 1;
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();
        }
        else
        {
            var parsed = Guid.TryParse(newCalculation.SessionId.Trim(), out var incomingSessionId);

            if (!parsed) {
                FSLogger.Error("ComputationController: calculate -  Invalid SessionId provided");
                return BadRequest("Invalid Session Id");
            }


            var sessionFromDB = await _context.Sessions.FindAsync(incomingSessionId);

            if (sessionFromDB == null)
            {
                FSLogger.Error("ComputationController: calculate -  SessionId not found in DB");
                return NotFound();
            }
            else
            {
                session = sessionFromDB;
                entityComputation = result.ToComputationModel(session.Id);
                entityComputation.Position = session.NextPosition;
                session.NextPosition += 1;
                session.Computations.Add(entityComputation);
            }

        }

        await _context.SaveChangesAsync();
        var dto = _mapper.Map<ComputationDTO>(entityComputation);
        FSLogger.Dispose();
        return Ok(dto);
    }



    // GET: api/Computation
    [HttpGet]
    public async Task<ActionResult<List<SessionModel>>> GetResults()
    {
        var results = await _context.Sessions
            .Include(s => s.Computations)
            .ToListAsync();
        return results;

    }



    // GET: api/Results/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ComputationModel>> GetResult(int id)
    {
        var result = await _context.ComputationResults.FindAsync(id);

        if (result == null)
        {
            return NotFound();
        }

        return result;
    }

    // PUT: api/Results/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ComputationModel>> PutResult(int id, [FromBody] NewCalculationDTO newCalculation)
    {
        var itemToUpdate = await _context.ComputationResults.FindAsync(id);

        if (itemToUpdate == null)
        {
            return NotFound();
        }
        var result = InputProcessor.Process(newCalculation.Expression);

        itemToUpdate.Expression = newCalculation.Expression;
        itemToUpdate.Value = result.Value.Value;
        itemToUpdate.IsSuccess = result.IsSuccess;
        itemToUpdate.EditedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(itemToUpdate);
    }

    [HttpPut("{id}/position")]
    public async Task<ActionResult<ComputationModel>> UpdatePosition(int id, [FromBody] NewPositionDTO newPosition)
    {
        var itemToUpdate = await _context.ComputationResults.FindAsync(id);

        if (itemToUpdate == null)
        {
            return NotFound();
        }
        var sessionPositions = await _context.ComputationResults
            .Where(c => c.SessionId == itemToUpdate.SessionId)
            .Select(c => c.Position)
            .ToListAsync();
        var sessionComputation = await _context.ComputationResults
            .Where(c => c.SessionId == itemToUpdate.SessionId)
            .ToListAsync();

        if (sessionPositions.Any(p => p == newPosition.Position))
        {
            if (itemToUpdate.Position > newPosition.Position)
            {
                sessionComputation
                    .Where(s => s.Position >= newPosition.Position && s.Position < itemToUpdate.Position)
                    .ToList()
                    .ForEach(c => c.Position += 1);
            }
            else
            {
                sessionComputation
                    .Where(s => s.Position <= newPosition.Position && s.Position > itemToUpdate.Position)
                    .ToList()
                    .ForEach(c => c.Position -= 1);
            }
            itemToUpdate.Position = newPosition.Position;

        }
        else
        {
            return BadRequest("Invalid position value.");
        }


        await _context.SaveChangesAsync();

        return Ok(sessionComputation);
    }

    // DELETE: api/Results/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteResult(int id)
    {
        var result = await _context.ComputationResults.FindAsync(id);
        if (result == null)
        {
            return NotFound();
        }


        var session = await _context.Sessions
            .Include(s => s.Computations)
            .FirstOrDefaultAsync(s => s.Id == result.SessionId);

        if (session != null)
        {
            var computationIndex = session.Computations.FindIndex(c => c.Id == result.Id);
            if (computationIndex >= 0)
            {
                session.Computations.RemoveAt(computationIndex);
                var toShift = session.Computations
                    .Where(c => c.Position > result.Position)
                    .ToList();
                foreach (var c in toShift)
                {
                    c.Position--;
                }
                session.NextPosition -= 1;

                _context.ComputationResults.Remove(result);
            }
        }


        await _context.SaveChangesAsync();

        return NoContent();
    }
}
