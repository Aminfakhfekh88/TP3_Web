using Microsoft.AspNetCore.Mvc;
using TP3_Web.Models;
using TP3_Web.Repositories;

namespace TP3_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoituresController : ControllerBase
    {
        private readonly IVoitureRepository _voitureRepository;

        public VoituresController(IVoitureRepository voitureRepository)
        {
            _voitureRepository = voitureRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<voiture>>> GetVoitures()
        {
            var voitures = await _voitureRepository.GetAllAsync();
            return Ok(voitures);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<voiture>> GetVoiture(int id)
        {
            var voiture = await _voitureRepository.GetByIdAsync(id);
            if (voiture == null)
            {
                return NotFound();
            }
            return Ok(voiture);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<voiture>>> GetVoituresByCategory(int categoryId)
        {
            var voitures = await _voitureRepository.GetByCategoryIdAsync(categoryId);
            return Ok(voitures);
        }

        [HttpPost]
        public async Task<ActionResult<voiture>> CreateVoiture(voiture voiture)
        {
            if (voiture == null || string.IsNullOrWhiteSpace(voiture.Name) || string.IsNullOrWhiteSpace(voiture.Model))
            {
                return BadRequest("Name and Model are required.");
            }

            var created = await _voitureRepository.AddAsync(voiture);
            return CreatedAtAction(nameof(GetVoiture), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVoiture(int id, voiture voiture)
        {
            if (voiture == null || string.IsNullOrWhiteSpace(voiture.Name) || string.IsNullOrWhiteSpace(voiture.Model))
            {
                return BadRequest("Name and Model are required.");
            }

            var updated = await _voitureRepository.UpdateAsync(id, voiture);
            if (updated == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVoiture(int id)
        {
            var deleted = await _voitureRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
