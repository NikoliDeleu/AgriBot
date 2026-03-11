using AgriSense.API.DTOs.Admin;
using AgriSense.API.Interfaces;
using AgriSense.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CulturesController : ControllerBase
    {
        private readonly ICultureRepository _repository;

        public CulturesController(ICultureRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CultureDto>>> GetAll()
        {
            try
            {
                var cultures = await _repository.GetAllWithCropsAsync();
                var cultureDtos = cultures.Select(c => new CultureDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    CropIds = c.Crops.Select(crop => crop.Id).ToList()
                });

                return Ok(cultureDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving cultures", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CultureDto>> GetById(int id)
        {
            try
            {
                var culture = await _repository.GetByIdWithCropsAsync(id);
                if (culture == null)
                    return NotFound(new { message = $"Culture with ID {id} not found" });

                var cultureDto = new CultureDto
                {
                    Id = culture.Id,
                    Name = culture.Name,
                    Description = culture.Description,
                    CropIds = culture.Crops.Select(crop => crop.Id).ToList()
                };

                return Ok(cultureDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving culture", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CultureDto>> Create([FromBody] CreateCultureDto createDto)
        {
            try
            {
                var culture = new Culture
                {
                    Name = createDto.Name,
                    Description = createDto.Description
                };

                var createdCulture = await _repository.AddWithCropsAsync(culture, createDto.CropIds);

                var cultureDto = new CultureDto
                {
                    Id = createdCulture.Id,
                    Name = createdCulture.Name,
                    Description = createdCulture.Description,
                    CropIds = createdCulture.Crops.Select(c => c.Id).ToList()
                };

                return CreatedAtAction(nameof(GetById), new { id = cultureDto.Id }, cultureDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating culture", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CultureDto>> Update(int id, [FromBody] UpdateCultureDto updateDto)
        {
            try
            {
                if (!await _repository.ExistsAsync(id))
                    return NotFound(new { message = $"Culture with ID {id} not found" });

                var culture = new Culture
                {
                    Id = id,
                    Name = updateDto.Name,
                    Description = updateDto.Description
                };

                var updatedCulture = await _repository.UpdateWithCropsAsync(culture, updateDto.CropIds);

                var cultureDto = new CultureDto
                {
                    Id = updatedCulture.Id,
                    Name = updatedCulture.Name,
                    Description = updatedCulture.Description,
                    CropIds = updatedCulture.Crops.Select(c => c.Id).ToList()
                };

                return Ok(cultureDto);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating culture", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = $"Culture with ID {id} not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting culture", error = ex.Message });
            }
        }
    }
}
