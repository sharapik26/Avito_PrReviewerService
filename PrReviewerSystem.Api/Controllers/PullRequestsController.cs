using Microsoft.AspNetCore.Mvc;
using PrReviewerSystem.Application.DTOs;
using PrReviewerSystem.Application.Interfaces.IServices;

namespace PrReviewerSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PullRequestsController : ControllerBase
    {
        private readonly IPullRequestService _prService;

        public PullRequestsController(IPullRequestService prService)
        {
            _prService = prService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PullRequestDTO>> Get(Guid id)
        {
            try
            {
                var pr = await _prService.GetByIdAsync(id);
                return Ok(pr);
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PullRequestDTO>>> GetAll()
        {
            var prs = await _prService.GetAllAsync();
            return Ok(prs);
        }

        [HttpPost]
        public async Task<ActionResult<PullRequestDTO>> Create([FromBody] CreatePullRequestRequest request)
        {
            try
            {
                var pr = await _prService.CreateAsync(request.Title, request.AuthorId);
                return CreatedAtAction(nameof(Get), new { id = pr.Id }, pr);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PullRequestDTO>> Update(Guid id, [FromBody] UpdatePullRequestRequest request)
        {
            try
            {
                var pr = await _prService.UpdateAsync(id, request.Title);
                return Ok(pr);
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
                await _prService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        [HttpPost("{id}/assign-reviewers")]
        public async Task<IActionResult> AssignReviewers(Guid id, [FromBody] List<Guid> reviewerIds)
        {
            try
            {
                await _prService.AssignReviewersAsync(id, reviewerIds);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("{id}/change-status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeStatusRequest request)
        {
            try
            {
                await _prService.ChangeStatusAsync(id, request.Status);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }

    public class CreatePullRequestRequest
    {
        public string Title { get; set; }
        public Guid AuthorId { get; set; }
    }

    public class UpdatePullRequestRequest
    {
        public string Title { get; set; }
    }

    public class ChangeStatusRequest
    {
        public string Status { get; set; }
    }
}
