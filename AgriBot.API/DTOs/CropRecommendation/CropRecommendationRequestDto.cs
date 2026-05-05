namespace AgriSense.API.DTOs.CropRecommendation
{
    public class CropRecommendationRequestDto
    {
        /// <summary>
        /// User ID who is requesting recommendations
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Purpose: "personal" for personal use, "profit" for profit maximization
        /// </summary>
        public string Purpose { get; set; } = null!;

        /// <summary>
        /// Locality ID
        /// </summary>
        public int LocalityId { get; set; }

        /// <summary>
        /// Exact Latitude from frontend (optional, overrides Locality lat)
        /// </summary>
        public double? Latitude { get; set; }

        /// <summary>
        /// Exact Longitude from frontend (optional, overrides Locality lon)
        /// </summary>
        public double? Longitude { get; set; }

        /// <summary>
        /// Season ID (0 - Winter, 1 - Spring, 2 - Summer, 3 - Autumn)
        /// </summary>
        public int SeasonId { get; set; }

        /// <summary>
        /// Soil type ID (1 - Chernozem, 2 - Sandy, 3 - Clay, 4 - Loamy)
        /// </summary>
        public int SoilTypeId { get; set; }

        /// <summary>
        /// Seeding area in hectares
        /// </summary>
        public double SeededAreaHectares { get; set; }

        /// <summary>
        /// Budget in MDL (optional)
        /// </summary>
        public decimal? BudgetMdl { get; set; }
    }
}
