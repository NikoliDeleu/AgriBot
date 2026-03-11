using AgriSense.API.DTOs.Admin;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CropsController : ControllerBase
    {
        private readonly ICropRepository _repository;

        public CropsController(ICropRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CropDto>>> GetAll()
        {
            var crops = await _repository.GetAllAsync();
            var cropDtos = crops.Select(c => new CropDto
            {
                Id = c.Id,
                Name = c.Name,
                OptimalSoilType = (int)c.OptimalSoilType,
                MinTemperature = c.MinTemperature,
                MaxTemperature = c.MaxTemperature,
                AvgYieldPerHa = c.AvgYieldPerHa,
                SeedPricePerHectareMdl = c.SeedPricePerHectareMdl,
                ProductPricePerTonMdl = c.ProductPricePerTonMdl,
                LikeabilityModifier = c.LikeabilityModifier,
                SuitableSeasonId = c.SuitableSeasonId
            });

            return Ok(cropDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CropDto>> GetById(int id)
        {
            var crop = await _repository.GetByIdAsync(id);
            if (crop == null)
                return NotFound();

            var cropDto = new CropDto
            {
                Id = crop.Id,
                Name = crop.Name,
                OptimalSoilType = (int)crop.OptimalSoilType,
                MinTemperature = crop.MinTemperature,
                MaxTemperature = crop.MaxTemperature,
                AvgYieldPerHa = crop.AvgYieldPerHa,
                SeedPricePerHectareMdl = crop.SeedPricePerHectareMdl,
                ProductPricePerTonMdl = crop.ProductPricePerTonMdl,
                LikeabilityModifier = crop.LikeabilityModifier,
                SuitableSeasonId = crop.SuitableSeasonId
            };

            return Ok(cropDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CropDto>> Create([FromBody] CreateCropDto createDto)
        {
            var crop = new Crop
            {
                Name = createDto.Name,
                OptimalSoilType = (SoilType)createDto.OptimalSoilType,
                MinTemperature = createDto.MinTemperature,
                MaxTemperature = createDto.MaxTemperature,
                AvgYieldPerHa = createDto.AvgYieldPerHa,
                SeedPricePerHectareMdl = createDto.SeedPricePerHectareMdl,
                ProductPricePerTonMdl = createDto.ProductPricePerTonMdl,
                LikeabilityModifier = createDto.LikeabilityModifier,
                SuitableSeasonId = createDto.SuitableSeasonId
            };

            var createdCrop = await _repository.AddAsync(crop);

            var cropDto = new CropDto
            {
                Id = createdCrop.Id,
                Name = createdCrop.Name,
                OptimalSoilType = (int)createdCrop.OptimalSoilType,
                MinTemperature = createdCrop.MinTemperature,
                MaxTemperature = createdCrop.MaxTemperature,
                AvgYieldPerHa = createdCrop.AvgYieldPerHa,
                SeedPricePerHectareMdl = createdCrop.SeedPricePerHectareMdl,
                ProductPricePerTonMdl = createdCrop.ProductPricePerTonMdl,
                LikeabilityModifier = createdCrop.LikeabilityModifier,
                SuitableSeasonId = createdCrop.SuitableSeasonId
            };

            return CreatedAtAction(nameof(GetById), new { id = cropDto.Id }, cropDto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CropDto>> Update(int id, [FromBody] UpdateCropDto updateDto)
        {
            if (!await _repository.ExistsAsync(id))
                return NotFound();

            var crop = await _repository.GetByIdAsync(id);
            if (crop == null)
                return NotFound();

            crop.Name = updateDto.Name;
            crop.OptimalSoilType = (SoilType)updateDto.OptimalSoilType;
            crop.MinTemperature = updateDto.MinTemperature;
            crop.MaxTemperature = updateDto.MaxTemperature;
            crop.AvgYieldPerHa = updateDto.AvgYieldPerHa;
            crop.SeedPricePerHectareMdl = updateDto.SeedPricePerHectareMdl;
            crop.ProductPricePerTonMdl = updateDto.ProductPricePerTonMdl;
            crop.LikeabilityModifier = updateDto.LikeabilityModifier;
            crop.SuitableSeasonId = updateDto.SuitableSeasonId;

            var updatedCrop = await _repository.UpdateAsync(crop);

            var cropDto = new CropDto
            {
                Id = updatedCrop.Id,
                Name = updatedCrop.Name,
                OptimalSoilType = (int)updatedCrop.OptimalSoilType,
                MinTemperature = updatedCrop.MinTemperature,
                MaxTemperature = updatedCrop.MaxTemperature,
                AvgYieldPerHa = updatedCrop.AvgYieldPerHa,
                SeedPricePerHectareMdl = updatedCrop.SeedPricePerHectareMdl,
                ProductPricePerTonMdl = updatedCrop.ProductPricePerTonMdl,
                LikeabilityModifier = updatedCrop.LikeabilityModifier,
                SuitableSeasonId = updatedCrop.SuitableSeasonId
            };

            return Ok(cropDto);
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

        [HttpPost("{cropId}/cultures/{cultureId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AssignCulture(int cropId, int cultureId)
        {
            var result = await _repository.AssignCultureAsync(cropId, cultureId);
            if (!result)
                return NotFound(new { message = $"Crop with ID {cropId} or Culture with ID {cultureId} not found" });

            return Ok(new { message = $"Culture {cultureId} successfully assigned to Crop {cropId}" });
        }

        [HttpDelete("{cropId}/cultures/{cultureId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RemoveCulture(int cropId, int cultureId)
        {
            var result = await _repository.RemoveCultureAsync(cropId, cultureId);
            if (!result)
                return NotFound(new { message = $"Crop with ID {cropId} or Culture with ID {cultureId} not found" });

            return Ok(new { message = $"Culture {cultureId} successfully removed from Crop {cropId}" });
        }
    }
}
