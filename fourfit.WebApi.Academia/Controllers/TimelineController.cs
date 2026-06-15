using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Timeline;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class TimelineController : ControllerBase
    {
        private readonly ITimelineReadService _timelineReadService;

        public TimelineController(ITimelineReadService timelineReadService)
        {
            _timelineReadService = timelineReadService;
        }

        [HttpGet("AlunoHome")]
        public async Task<IActionResult> AlunoHome([FromQuery] int limit = 20, CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _timelineReadService.ListarAlunoHomeAsync(limit, cancellationToken);
                return Ok(items);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
