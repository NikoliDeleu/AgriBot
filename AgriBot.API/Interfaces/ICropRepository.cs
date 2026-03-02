namespace AgriSense.API.Interfaces
{
    public interface ICropRepository : IRepository<Crop>
    {
        Task<Crop?> GetByIdWithCulturesAsync(int id);
        Task<bool> AssignCultureAsync(int cropId, int cultureId);
        Task<bool> RemoveCultureAsync(int cropId, int cultureId);
    }
}
