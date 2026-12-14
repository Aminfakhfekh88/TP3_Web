namespace TP3_Web.Models
{
    public class voiture
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;

        public int CategoryVoitureId { get; set; }
        public CategoryVoiture? CategoryVoiture { get; set; }
    }
}
