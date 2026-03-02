namespace AgriSense.API.DTOs.Admin
{
    public class CultureDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<int> CropIds { get; set; } = new List<int>();
    }

    public class CreateCultureDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<int> CropIds { get; set; } = new List<int>();
    }

    public class UpdateCultureDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<int> CropIds { get; set; } = new List<int>();
    }
}
