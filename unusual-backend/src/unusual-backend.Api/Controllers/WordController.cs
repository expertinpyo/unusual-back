using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using unusual_backend.Application.DTOs;
using unusual_backend.Application.Services.IServices;

namespace unusual_backend.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WordController : ControllerBase
    {
        private readonly IWordService _wordService;

        public WordController(IWordService wordService)
        {
            _wordService = wordService;
        }

        [HttpGet("by-deck/{deckId:guid}")]
        public async Task<ActionResult<IReadOnlyList<WordDTOs.DetailResponse>>> GetWordsByDeckAsync(
            [FromRoute] Guid deckId,
            CancellationToken ct = default)
        {
            var result = await _wordService.GetWordsByDeckAsync(deckId, ct);
            return Ok(result);
        }

        [HttpGet("by-deck/{deckId:guid}/paged")]
        public async Task<ActionResult<WordDTOs.PagedResponse>> GetWordsByDeckPagedAsync(
            [FromRoute] Guid deckId,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 20,
            [FromQuery] string sortBy = "createdAt",
            [FromQuery] bool ascending = false,
            CancellationToken ct = default)
        {
            var result = await _wordService.GetWordsByDeckPagedAsync(deckId, offset, limit, sortBy, ascending, ct);
            return Ok(result);
        }

        [HttpGet("{wordId:guid}")]
        public async Task<ActionResult<WordDTOs.DetailResponse>> GetByWordIdAsync(
            [FromRoute] Guid wordId,
            CancellationToken ct = default)
        {
            var result = await _wordService.GetByIdAsync(wordId, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> AddAsync(
            [FromBody] WordDTOs.CreateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody is null) return BadRequest("Body is required");

            var result = await _wordService.AddAsync(reqBody, ct);
            return Ok(result);
        }

        [HttpPost("bulk")]
        public async Task<ActionResult<List<Guid>>> BulkAddAsync(
            [FromBody] WordDTOs.BulkCreateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody?.Words is null || reqBody.Words.Count == 0)
                return BadRequest("At least one word is required");

            var result = await _wordService.BulkAddAsync(reqBody.Words, ct);
            return Ok(result);
        }

        [HttpPut("{wordId:guid}")]
        public async Task<ActionResult> UpdateAsync(
            [FromRoute] Guid wordId,
            [FromBody] WordDTOs.UpdateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody is null) return BadRequest("Body is required");

            var result = await _wordService.UpdateAsync(wordId, reqBody, ct);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{wordId:guid}")]
        public async Task<ActionResult> DeleteAsync(
            [FromRoute] Guid wordId,
            CancellationToken ct = default)
        {
            var result = await _wordService.DeleteAsync(wordId, ct);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
