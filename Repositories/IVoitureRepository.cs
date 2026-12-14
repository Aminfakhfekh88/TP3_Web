using TP3_Web.Models;

namespace TP3_Web.Repositories
{
    public interface IVoitureRepository
    {
        Task<List<voiture>> GetAllAsync();
        Task<voiture?> GetByIdAsync(int id);
        Task<List<voiture>> GetByCategoryIdAsync(int categoryId);
        Task<voiture> AddAsync(voiture voiture);
        Task<voiture?> UpdateAsync(int id, voiture voiture);
        Task<bool> DeleteAsync(int id);
    }
}
