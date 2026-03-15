using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using unusual_backend.Api.Extensions;
using unusual_backend.Application.DTOs;
using unusual_backend.Application.Services.IServices;

namespace unusual_backend.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserDTOs.Detail>> GetMeAsync(
            CancellationToken ct = default)
        {
            var userId = User.GetUserId();
            var result = await _userService.GetByIdAsync(userId, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpGet("{userId:guid}")]
        public async Task<ActionResult<UserDTOs.Detail>> GetByIdAsync(
            [FromRoute] Guid userId,
            CancellationToken ct = default)
        {
            var result = await _userService.GetByIdAsync(userId, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpGet("by-email")]
        public async Task<ActionResult<UserDTOs.Detail>> GetByEmailAsync(
            [FromQuery] string email,
            CancellationToken ct = default)
        {
            var result = await _userService.GetByEmailAsync(email, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{userId:guid}")]
        public async Task<ActionResult> UpdateAsync(
            [FromRoute] Guid userId,
            [FromBody] UserDTOs.UpdateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody is null) return BadRequest("Body is required");

            var result = await _userService.UpdateAsync(userId, reqBody, ct);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
