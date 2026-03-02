using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Repositories
{
    public class CropRepository : Repository<Crop>, ICropRepository
    {
        private readonly AgriSenseDbContext _context;

        public CropRepository(AgriSenseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Crop?> GetByIdWithCulturesAsync(int id)
        {
            return await _context.Crops
                .Include(c => c.Cultures)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> AssignCultureAsync(int cropId, int cultureId)
        {
            var crop = await _context.Crops
                .Include(c => c.Cultures)
                .FirstOrDefaultAsync(c => c.Id == cropId);

            if (crop == null)
                return false;

            var culture = await _context.Cultures.FindAsync(cultureId);
            if (culture == null)
                return false;

            if (crop.Cultures.Any(c => c.Id == cultureId))
                return true;

            crop.Cultures.Add(culture);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveCultureAsync(int cropId, int cultureId)
        {
            var crop = await _context.Crops
                .Include(c => c.Cultures)
                .FirstOrDefaultAsync(c => c.Id == cropId);

            if (crop == null)
                return false;

            var culture = crop.Cultures.FirstOrDefault(c => c.Id == cultureId);
            if (culture == null)
                return false;

            crop.Cultures.Remove(culture);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
