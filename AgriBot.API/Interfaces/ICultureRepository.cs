using AgriSense.API.Models;

namespace AgriSense.API.Interfaces
{
    public interface ICultureRepository : IRepository<Culture>
    {
        Task<Culture?> GetByIdWithCropsAsync(int id);
        Task<IEnumerable<Culture>> GetAllWithCropsAsync();
        Task<Culture> AddWithCropsAsync(Culture culture, List<int> cropIds);
        Task<Culture> UpdateWithCropsAsync(Culture culture, List<int> cropIds);
    }
}
