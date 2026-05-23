using APBS_05.DTO;
using APBS_05.Services;

namespace APBS_05.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PcResponseDto>>> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();

        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    public async Task<ActionResult<PcWithComponentsResponseDto>> GetComponentsByPcId(int id)
    {
        var pc = await _pcService.GetComponentsByPcIdAsync(id);

        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpPost]
    public async Task<ActionResult<PcResponseDto>> Create(PcRequestDto request)
    {
        var createdPc = await _pcService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetComponentsByPcId),
            new { id = createdPc.Id },
            createdPc
        );
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PcResponseDto>> Update(int id, PcRequestDto request)
    {
        var updatedPc = await _pcService.UpdateAsync(id, request);

        if (updatedPc is null)
        {
            return NotFound();
        }

        return Ok(updatedPc);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}