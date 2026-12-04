using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TP3_Web.Models;

namespace TP3_Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoitureController : ControllerBase
    {
        public static List<voiture> voitures = new List<voiture>
        {
            new voiture { Id = 1, Name = "Toyota", Model = "Corolla" },
            new voiture { Id = 2, Name = "Honda", Model = "Civic" },
            new voiture { Id = 3, Name = "Ford", Model = "Mustang" }
        };
        [HttpGet("GetVoitures")]
        public ActionResult<List<voiture>> GetVoitures()
        {
            return Ok(voitures);
        }


        [HttpGet("GetVoituresById/{id}")]
        public ActionResult<voiture> GetVoitureById(int id)
        {
            var  voiture = voitures.FirstOrDefault(v => v.Id == id);
            if (voiture == null)
            {
                return NotFound();
            }
            return Ok(voiture);
        }
        [HttpPost("AddVoiture")]
        public ActionResult AddVoiture([FromBody] voiture voiture)
        {
            if(voiture == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrEmpty(voiture.Name ))
            {
                return BadRequest("Name and Model are required.");
            }
            voitures.Add(voiture);
            return CreatedAtAction(nameof(GetVoitureById), new { id = voiture.Id }, voiture);
        }
        [HttpPut("UpdateVoiture/{id}")]
        public ActionResult UpdateVoiture(int id, [FromBody] voiture voiture)
        {
            var existingVoiture = voitures.FirstOrDefault(v => v.Id == id);
            if (existingVoiture == null)
            {
                return NotFound();
            }
            voitures.Remove(existingVoiture);
            voitures.Add(voiture);
            return Ok(voiture);
        }
        [HttpDelete("DeleteVoiture/{id}")]
        public ActionResult DeleteVoiture(int id)
        {
            var voiture = voitures.FirstOrDefault(v => v.Id == id);
            if (voiture == null)
            {
                return NotFound();
            }
            voitures.Remove(voiture);
            return Ok();
        }   
    }
}
