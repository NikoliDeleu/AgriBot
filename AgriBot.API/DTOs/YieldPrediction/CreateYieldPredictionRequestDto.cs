namespace AgriSense.API.DTOs.YieldPrediction
{
    public class CreateYieldPredictionRequestDto
    {
        public Guid UserId { get; set; }
        public int CropId { get; set; }
        public int LocalityId { get; set; }
        public int SeasonId { get; set; }
        public int SoilTypeId { get; set; }
        public double SeededAreaHectares { get; set; }
    }
}
