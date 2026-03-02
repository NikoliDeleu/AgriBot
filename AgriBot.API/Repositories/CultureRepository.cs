using AgriSense.API.Interfaces;
using AgriSense.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Repositories
{
    public class CultureRepository : Repository<Culture>, ICultureRepository
    {
        private readonly AgriSenseDbContext _context;

        public CultureRepository(AgriSenseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Culture?> GetByIdWithCropsAsync(int id)
        {
            return await _context.Cultures
                .Include(c => c.Crops)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Culture>> GetAllWithCropsAsync()
        {
            return await _context.Cultures
                .Include(c => c.Crops)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Culture> AddWithCropsAsync(Culture culture, List<int> cropIds)
        {
            if (cropIds != null && cropIds.Any())
            {
                var crops = await _context.Crops
                    .Where(c => cropIds.Contains(c.Id))
                    .ToListAsync();
                
                culture.Crops = crops;
            }

            await _context.Cultures.AddAsync(culture);
            await _context.SaveChangesAsync();
            
            return await _context.Cultures
                .Include(c => c.Crops)
                .FirstOrDefaultAsync(c => c.Id == culture.Id) ?? culture;
        }

        public async Task<Culture> UpdateWithCropsAsync(Culture culture, List<int> cropIds)
        {
            var existingCulture = await _context.Cultures
                .Include(c => c.Crops)
                .FirstOrDefaultAsync(c => c.Id == culture.Id);

            if (existingCulture == null)
                throw new InvalidOperationException($"Culture with ID {culture.Id} not found");

            existingCulture.Name = culture.Name;
            existingCulture.Description = culture.Description;

            existingCulture.Crops.Clear();

            if (cropIds != null && cropIds.Any())
            {
                var crops = await _context.Crops
                    .Where(c => cropIds.Contains(c.Id))
                    .ToListAsync();
                
                foreach (var crop in crops)
                {
                    existingCulture.Crops.Add(crop);
                }
            }

            _context.Entry(existingCulture).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return await _context.Cultures
                .Include(c => c.Crops)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == existingCulture.Id) ?? existingCulture;
        }
    }
}
