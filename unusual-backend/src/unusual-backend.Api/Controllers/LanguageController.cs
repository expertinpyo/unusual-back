using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using unusual_backend.Application.DTOs;
using unusual_backend.Domain.Repositories;

namespace unusual_backend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class LanguageController : ControllerBase
    {
        private readonly ILanguageRepository _repo;

        public LanguageController(ILanguageRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<LanguageDTOs.Item>>> GetAll(CancellationToken ct)
        {
            var languages = await _repo.GetAllAsync(ct);
            var items = languages.Select(l => new LanguageDTOs.Item
            {
                Code = l.Code,
                Name = l.Name,
                FlagCode = l.FlagCode
            }).ToList();

            return Ok(items);
        }
    }
}
