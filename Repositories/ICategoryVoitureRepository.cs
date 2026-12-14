using TP3_Web.Models;

namespace TP3_Web.Repositories
{
    public interface ICategoryVoitureRepository
    {
        Task<List<CategoryVoiture>> GetAllAsync();
        Task<CategoryVoiture?> GetByIdAsync(int id);
        Task<CategoryVoiture> AddAsync(CategoryVoiture category);
        Task<CategoryVoiture?> UpdateAsync(int id, CategoryVoiture category);
        Task<bool> DeleteAsync(int id);
    }
}
