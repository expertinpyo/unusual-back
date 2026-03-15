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
    public class StudyRecordController : ControllerBase
    {
        private readonly IStudyRecordService _studyRecordService;

        public StudyRecordController(IStudyRecordService studyRecordService)
        {
            _studyRecordService = studyRecordService;
        }

        [HttpGet]
        public async Task<ActionResult<StudyRecordDTOs.Item>> GetAsync(
            [FromQuery] Guid wordId,
            CancellationToken ct = default)
        {
            var userId = User.GetUserId();
            var result = await _studyRecordService.GetAsync(userId, wordId, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpGet("due")]
        public async Task<ActionResult<IReadOnlyList<StudyRecordDTOs.DueItem>>> GetDueListAsync(
            [FromQuery] int take = 20,
            CancellationToken ct = default)
        {
            var userId = User.GetUserId();
            var result = await _studyRecordService.GetDueListAsync(userId, take, ct);
            return Ok(result);
        }

        [HttpGet("queue/{deckId:guid}")]
        public async Task<ActionResult<IReadOnlyList<StudyRecordDTOs.DueItem>>> GetStudyQueueAsync(
            [FromRoute] Guid deckId,
            [FromQuery] int limit = 20,
            CancellationToken ct = default)
        {
            var userId = User.GetUserId();
            var result = await _studyRecordService.GetStudyQueueAsync(userId, deckId, limit, ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> UpsertAsync(
            [FromBody] StudyRecordDTOs.UpdateRequest reqBody,
            CancellationToken ct = default)
        {
            if (reqBody is null) return BadRequest("Body is required");

            // Override userId from JWT token
            var userId = User.GetUserId();
            var req = new StudyRecordDTOs.UpdateRequest
            {
                UserId = userId,
                WordId = reqBody.WordId,
                Quality = reqBody.Quality
            };

            var result = await _studyRecordService.UpsertAsync(req, ct);
            return Ok(result);
        }
    }
}
