namespace AgriSense.API.DTOs.Admin
{
    public class LocalityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Region { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AverageSoilFertility { get; set; }
    }

    public class CreateLocalityDto
    {
        public string Name { get; set; } = null!;
        public string Region { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AverageSoilFertility { get; set; }
    }

    public class UpdateLocalityDto
    {
        public string Name { get; set; } = null!;
        public string Region { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AverageSoilFertility { get; set; }
    }
}
