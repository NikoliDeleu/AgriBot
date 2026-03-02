namespace AgriSense.API.Models
{
    public class Culture
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Crop> Crops { get; set; } = new List<Crop>();
    }
}
