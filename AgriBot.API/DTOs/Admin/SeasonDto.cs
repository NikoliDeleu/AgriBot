namespace AgriSense.API.DTOs.Admin
{
    public class SeasonDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public double AverageTemperature { get; set; }
    }

    public class CreateSeasonDto
    {
        public string Name { get; set; } = null!;
        public double AverageTemperature { get; set; }
    }

    public class UpdateSeasonDto
    {
        public string Name { get; set; } = null!;
        public double AverageTemperature { get; set; }
    }
}
