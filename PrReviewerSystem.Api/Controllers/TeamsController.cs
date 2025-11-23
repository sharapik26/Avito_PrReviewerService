using Microsoft.AspNetCore.Mvc;
using PrReviewerSystem.Application.DTOs;
using PrReviewerSystem.Application.Interfaces.IServices;

namespace PrReviewerSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamService _teamService;

        public TeamsController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TeamDTO>> Get(Guid id)
        {
            try
            {
                var team = await _teamService.GetByIdAsync(id);
                return Ok(team);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamDTO>>> GetAll()
        {
            var teams = await _teamService.GetAllAsync();
            return Ok(teams);
        }

        [HttpPost]
        public async Task<ActionResult<TeamDTO>> Create([FromBody] TeamDTO dto)
        {
            try
            {
                var team = await _teamService.CreateAsync(dto.Name, dto.Members);
                return CreatedAtAction(nameof(Get), new { id = team.Id }, team);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TeamDTO>> Update(Guid id, [FromBody] TeamDTO dto)
        {
            try
            {
                var team = await _teamService.UpdateAsync(id, dto.Name);
                return Ok(team);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _teamService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
