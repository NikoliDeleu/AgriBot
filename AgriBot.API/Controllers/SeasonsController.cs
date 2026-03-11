using AgriSense.API.DTOs.Admin;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeasonsController : ControllerBase
    {
        private readonly IRepository<Season> _repository;

        public SeasonsController(IRepository<Season> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeasonDto>>> GetAll()
        {
            var seasons = await _repository.GetAllAsync();
            var seasonDtos = seasons.Select(s => new SeasonDto
            {
                Id = s.Id,
                Name = s.Name,
                AverageTemperature = s.AverageTemperature
            });

            return Ok(seasonDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SeasonDto>> GetById(int id)
        {
            var season = await _repository.GetByIdAsync(id);
            if (season == null)
                return NotFound();

            var seasonDto = new SeasonDto
            {
                Id = season.Id,
                Name = season.Name,
                AverageTemperature = season.AverageTemperature
            };

            return Ok(seasonDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SeasonDto>> Create([FromBody] CreateSeasonDto createDto)
        {
            var season = new Season
            {
                Name = createDto.Name,
                AverageTemperature = createDto.AverageTemperature
            };

            var createdSeason = await _repository.AddAsync(season);

            var seasonDto = new SeasonDto
            {
                Id = createdSeason.Id,
                Name = createdSeason.Name,
                AverageTemperature = createdSeason.AverageTemperature
            };

            return CreatedAtAction(nameof(GetById), new { id = seasonDto.Id }, seasonDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SeasonDto>> Update(int id, [FromBody] UpdateSeasonDto updateDto)
        {
            if (!await _repository.ExistsAsync(id))
                return NotFound();

            var season = await _repository.GetByIdAsync(id);
            if (season == null)
                return NotFound();

            season.Name = updateDto.Name;
            season.AverageTemperature = updateDto.AverageTemperature;

            var updatedSeason = await _repository.UpdateAsync(season);

            var seasonDto = new SeasonDto
            {
                Id = updatedSeason.Id,
                Name = updatedSeason.Name,
                AverageTemperature = updatedSeason.AverageTemperature
            };

            return Ok(seasonDto);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
