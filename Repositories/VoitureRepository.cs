using Microsoft.EntityFrameworkCore;
using TP3_Web.Data;
using TP3_Web.Models;

namespace TP3_Web.Repositories
{
    public class VoitureRepository : IVoitureRepository
    {
        private readonly AppDbContext _context;

        public VoitureRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<voiture>> GetAllAsync()
        {
            return await _context.Voitures.Include(v => v.CategoryVoiture).ToListAsync();
        }

        public async Task<voiture?> GetByIdAsync(int id)
        {
            return await _context.Voitures.Include(v => v.CategoryVoiture).FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<List<voiture>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Voitures
                .Include(v => v.CategoryVoiture)
                .Where(v => v.CategoryVoitureId == categoryId)
                .ToListAsync();
        }

        public async Task<voiture> AddAsync(voiture voiture)
        {
            _context.Voitures.Add(voiture);
            await _context.SaveChangesAsync();
            return voiture;
        }

        public async Task<voiture?> UpdateAsync(int id, voiture voiture)
        {
            var existingVoiture = await _context.Voitures.FindAsync(id);
            if (existingVoiture == null)
            {
                return null;
            }

            existingVoiture.Name = voiture.Name;
            existingVoiture.Model = voiture.Model;
            existingVoiture.CategoryVoitureId = voiture.CategoryVoitureId;

            await _context.SaveChangesAsync();
            return existingVoiture;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var voiture = await _context.Voitures.FindAsync(id);
            if (voiture == null)
            {
                return false;
            }

            _context.Voitures.Remove(voiture);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
