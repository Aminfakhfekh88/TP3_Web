using Microsoft.EntityFrameworkCore;
using TP3_Web.Data;
using TP3_Web.Models;

namespace TP3_Web.Repositories
{
    public class CategoryVoitureRepository : ICategoryVoitureRepository
    {
        private readonly AppDbContext _context;

        public CategoryVoitureRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryVoiture>> GetAllAsync()
        {
            return await _context.CategoryVoitures.Include(c => c.Voitures).ToListAsync();
        }

        public async Task<CategoryVoiture?> GetByIdAsync(int id)
        {
            return await _context.CategoryVoitures.Include(c => c.Voitures).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<CategoryVoiture> AddAsync(CategoryVoiture category)
        {
            _context.CategoryVoitures.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<CategoryVoiture?> UpdateAsync(int id, CategoryVoiture category)
        {
            var existing = await _context.CategoryVoitures.FindAsync(id);
            if (existing == null)
            {
                return null;
            }

            existing.Name = category.Name;
            existing.Description = category.Description;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.CategoryVoitures.FindAsync(id);
            if (category == null)
            {
                return false;
            }

            _context.CategoryVoitures.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
