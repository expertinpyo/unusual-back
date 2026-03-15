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
    public class DeckController : ControllerBase
    {
        private readonly IDeckService _deckService;

        public DeckController(IDeckService deckService)
        {
            _deckService = deckService;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IReadOnlyList<DeckDTOs.DetailResponse>>> GetDecksByAuthorAsync(
            CancellationToken ct = default)
        {
            var userId = User.GetUserId();
            var result = await _deckService.GetDecksByAuthorAsync(userId, ct);
            return Ok(result);
        }

        [HttpGet("{deckId:guid}")]
        public async Task<ActionResult<DeckDTOs.DetailResponse>> GetByDeckIdAsync(
            [FromRoute] Guid deckId,
            CancellationToken ct = default)
        {
            var result = await _deckService.GetByIdAsync(deckId, ct);
            return Ok(result);
        }

        [HttpGet("progress")]
        public async Task<ActionResult<IReadOnlyList<DeckDTOs.StudyProgress>>> GetStudyProgressAsync(
            CancellationToken ct = default)
        {
            var userId = User.GetUserId();
            var result = await _deckService.GetStudyProgressAsync(userId, ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<DeckDTOs.DetailResponse>> AddAsync(
            [FromBody] DeckDTOs.CreateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody is null) return BadRequest("Body is required");

            var userId = User.GetUserId();
            var result = await _deckService.AddAsync(userId, reqBody, ct);
            return Ok(result);
        }

        [HttpPut("{deckId:guid}")]
        public async Task<ActionResult<DeckDTOs.DetailResponse>> UpdateAsync(
            [FromRoute] Guid deckId,
            [FromBody] DeckDTOs.UpdateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody is null) return BadRequest("Body is required");

            var result = await _deckService.UpdateAsync(deckId, reqBody, ct);
            return Ok(result);
        }

        [HttpDelete("{deckId:guid}")]
        public async Task<ActionResult<DeckDTOs.DetailResponse>> DeleteAsync(
            [FromRoute] Guid deckId,
            CancellationToken ct = default)
        {
            var result = await _deckService.DeleteAsync(deckId, ct);
            if (!result) return NotFound();

            return NoContent();
        }
    }
}
