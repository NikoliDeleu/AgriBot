public class LandPlot
{
    public int Id { get; set; }

    public Guid UserId { get; set; }
    public int LocalityId { get; set; }

    public double AreaHectares { get; set; }
    public SoilType SoilType { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public User User { get; set; } = null!;
    public Locality Locality { get; set; } = null!;
}
