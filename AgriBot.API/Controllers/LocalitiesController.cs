using AgriSense.API.DTOs.Admin;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalitiesController : ControllerBase
    {
        private readonly IRepository<Locality> _repository;

        public LocalitiesController(IRepository<Locality> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LocalityDto>>> GetAll()
        {
            var localities = await _repository.GetAllAsync();
            var localityDtos = localities.Select(l => new LocalityDto
            {
                Id = l.Id,
                Name = l.Name,
                Region = l.Region,
                Latitude = l.Latitude,
                Longitude = l.Longitude,
                AverageSoilFertility = l.AverageSoilFertility
            });

            return Ok(localityDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LocalityDto>> GetById(int id)
        {
            var locality = await _repository.GetByIdAsync(id);
            if (locality == null)
                return NotFound();

            var localityDto = new LocalityDto
            {
                Id = locality.Id,
                Name = locality.Name,
                Region = locality.Region,
                Latitude = locality.Latitude,
                Longitude = locality.Longitude,
                AverageSoilFertility = locality.AverageSoilFertility
            };

            return Ok(localityDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LocalityDto>> Create([FromBody] CreateLocalityDto createDto)
        {
            var locality = new Locality
            {
                Name = createDto.Name,
                Region = createDto.Region,
                Latitude = createDto.Latitude,
                Longitude = createDto.Longitude,
                AverageSoilFertility = createDto.AverageSoilFertility
            };

            var createdLocality = await _repository.AddAsync(locality);

            var localityDto = new LocalityDto
            {
                Id = createdLocality.Id,
                Name = createdLocality.Name,
                Region = createdLocality.Region,
                Latitude = createdLocality.Latitude,
                Longitude = createdLocality.Longitude,
                AverageSoilFertility = createdLocality.AverageSoilFertility
            };

            return CreatedAtAction(nameof(GetById), new { id = localityDto.Id }, localityDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LocalityDto>> Update(int id, [FromBody] UpdateLocalityDto updateDto)
        {
            if (!await _repository.ExistsAsync(id))
                return NotFound();

            var locality = await _repository.GetByIdAsync(id);
            if (locality == null)
                return NotFound();

            locality.Name = updateDto.Name;
            locality.Region = updateDto.Region;
            locality.Latitude = updateDto.Latitude;
            locality.Longitude = updateDto.Longitude;
            locality.AverageSoilFertility = updateDto.AverageSoilFertility;

            var updatedLocality = await _repository.UpdateAsync(locality);

            var localityDto = new LocalityDto
            {
                Id = updatedLocality.Id,
                Name = updatedLocality.Name,
                Region = updatedLocality.Region,
                Latitude = updatedLocality.Latitude,
                Longitude = updatedLocality.Longitude,
                AverageSoilFertility = updatedLocality.AverageSoilFertility
            };

            return Ok(localityDto);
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
