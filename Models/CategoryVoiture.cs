namespace TP3_Web.Models
{
    public class CategoryVoiture
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<voiture> Voitures { get; set; } = new List<voiture>();
    }
}
