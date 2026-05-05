using AgriSense.API.Configurations;
using AgriSense.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

public class AgriSenseDbContext : DbContext
{
    public AgriSenseDbContext()
    {
    }

    public AgriSenseDbContext(DbContextOptions<AgriSenseDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrEmpty(connectionString))
            {
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Locality> Localities => Set<Locality>();
    public DbSet<Crop> Crops => Set<Crop>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<YieldPrediction> YieldPredictions => Set<YieldPrediction>();
    public DbSet<AiRecommendation> AiRecommendations => Set<AiRecommendation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Culture> Cultures => Set<Culture>();
    public DbSet<UserHistory> UserHistories => Set<UserHistory>();
    public DbSet<EmailNotificationJob> EmailNotificationJobs => Set<EmailNotificationJob>();
    public DbSet<UserLocality> UserLocalities => Set<UserLocality>();
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        DbConfiguration.ConfigureUser(modelBuilder);
        DbConfiguration.ConfigureLocality(modelBuilder);
        DbConfiguration.ConfigureCrop(modelBuilder);
        DbConfiguration.ConfigureSeason(modelBuilder);
        DbConfiguration.ConfigureYieldPrediction(modelBuilder);
        DbConfiguration.ConfigureAiRecommendation(modelBuilder);
        DbConfiguration.ConfigureChatMessage(modelBuilder);
        DbConfiguration.ConfigureCulture(modelBuilder);
        DbConfiguration.ConfigureUserHistory(modelBuilder);
        DbConfiguration.ConfigureEmailNotificationJob(modelBuilder);

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed admin user with hashed password
        var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        
        // Hash the admin password using BCrypt
        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!@", workFactor: 12);
        
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = adminId,
            Email = "deleunicoleta20033002@gmail.com",
            PasswordHash = adminPasswordHash,
            Role = UserRole.Admin,
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // Seed seasons: 0 - Winter, 1 - Spring, 2 - Summer, 3 - Autumn
        modelBuilder.Entity<Season>().HasData(
            new Season
            {
                Id = 0,
                Name = "Winter",
                AverageTemperature = -5.0
            },
            new Season
            {
                Id = 1,
                Name = "Spring",
                AverageTemperature = 10.0
            },
            new Season
            {
                Id = 2,
                Name = "Summer",
                AverageTemperature = 22.0
            },
            new Season
            {
                Id = 3,
                Name = "Autumn",
                AverageTemperature = 8.0
            }
        );

        // Seed Localities
        modelBuilder.Entity<Locality>().HasData(
            new Locality { Id = 1, Name = "Chișinău", Region = "Center", Latitude = 47.0105, Longitude = 28.8638, AverageSoilFertility = 0.72 },
            new Locality { Id = 2, Name = "Bălți", Region = "North", Latitude = 47.7539, Longitude = 27.9189, AverageSoilFertility = 0.75 },
            new Locality { Id = 3, Name = "Bender (Tighina)", Region = "South", Latitude = 46.8316, Longitude = 29.4777, AverageSoilFertility = 0.78 },
            new Locality { Id = 4, Name = "Comrat", Region = "South", Latitude = 46.2946, Longitude = 28.6565, AverageSoilFertility = 0.81 },
            new Locality { Id = 5, Name = "Tiraspol", Region = "South", Latitude = 46.8403, Longitude = 29.6433, AverageSoilFertility = 0.80 },
            new Locality { Id = 6, Name = "Cahul", Region = "South", Latitude = 45.9072, Longitude = 28.1944, AverageSoilFertility = 0.83 },
            new Locality { Id = 7, Name = "Ungheni", Region = "Center", Latitude = 47.2103, Longitude = 27.8005, AverageSoilFertility = 0.77 },
            new Locality { Id = 8, Name = "Soroca", Region = "North", Latitude = 48.1550, Longitude = 28.2970, AverageSoilFertility = 0.74 },
            new Locality { Id = 9, Name = "Orhei", Region = "Center", Latitude = 47.3845, Longitude = 28.8247, AverageSoilFertility = 0.79 },
            new Locality { Id = 10, Name = "Edineț", Region = "North", Latitude = 48.1689, Longitude = 27.3034, AverageSoilFertility = 0.73 },
            new Locality { Id = 11, Name = "Hîncești", Region = "Center", Latitude = 46.8305, Longitude = 28.5906, AverageSoilFertility = 0.76 },
            new Locality { Id = 12, Name = "Strășeni", Region = "Center", Latitude = 47.1422, Longitude = 28.6077, AverageSoilFertility = 0.74 },
            new Locality { Id = 13, Name = "Căușeni", Region = "South", Latitude = 46.6367, Longitude = 29.4111, AverageSoilFertility = 0.82 }
        );

        // Seed Cultures
        modelBuilder.Entity<Culture>().HasData(
            new Culture { Id = 1, Name = "Cereals", Description = "Grain crops such as wheat, barley, rye, and corn cultivated for food and feed." },
            new Culture { Id = 2, Name = "Oilseeds", Description = "Crops grown for vegetable oil production, including sunflower and rapeseed." },
            new Culture { Id = 3, Name = "Legumes", Description = "Protein-rich crops such as peas, beans, lentils, and soybeans." },
            new Culture { Id = 4, Name = "Industrial Crops", Description = "Crops used for industrial processing, such as sugar beet and tobacco." },
            new Culture { Id = 5, Name = "Vegetables (Open Field)", Description = "Field-grown vegetables including tomatoes, peppers, cabbage, and onions." },
            new Culture { Id = 6, Name = "Vegetables (Greenhouse)", Description = "Protected cultivation of vegetables under greenhouse conditions." },
            new Culture { Id = 7, Name = "Fruits (Orchards)", Description = "Tree-grown fruits such as apples, pears, plums, and cherries." },
            new Culture { Id = 8, Name = "Berry Crops", Description = "Small fruit crops such as strawberries, raspberries, currants, and blueberries." },
            new Culture { Id = 9, Name = "Root Crops", Description = "Crops with edible roots such as carrots, beets, and radishes." },
            new Culture { Id = 10, Name = "Tuber Crops", Description = "Crops producing underground tubers, primarily potatoes." },
            new Culture { Id = 11, Name = "Melons and Gourds", Description = "Warm-season crops such as melons, watermelons, pumpkins, and squash." },
            new Culture { Id = 12, Name = "Fodder Crops", Description = "Crops cultivated for animal feed, including alfalfa and clover." },
            new Culture { Id = 13, Name = "Perennial Grasses", Description = "Long-term grass crops used for hay and pasture." },
            new Culture { Id = 14, Name = "Spices and Herbs", Description = "Aromatic and medicinal plants cultivated for culinary and industrial use." },
            new Culture { Id = 15, Name = "Technical Fiber Crops", Description = "Crops grown for fiber production, such as flax and hemp." }
        );

        // Seed Crops
        modelBuilder.Entity<Crop>().HasData(
            new Crop { Id = 1, Name = "Wheat", OptimalSoilType = SoilType.Chernozem, MinTemperature = 5, MaxTemperature = 25, AvgYieldPerHa = 4.5, SuitableSeasonId = 1, SeedPricePerHectareMdl = 1800, ProductPricePerTonMdl = 3600, LikeabilityModifier = 1.0, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 2, Name = "Barley", OptimalSoilType = SoilType.Chernozem, MinTemperature = 6, MaxTemperature = 24, AvgYieldPerHa = 4.0, SuitableSeasonId = 1, SeedPricePerHectareMdl = 1500, ProductPricePerTonMdl = 3200, LikeabilityModifier = 0.9, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 3, Name = "Corn", OptimalSoilType = SoilType.Chernozem, MinTemperature = 10, MaxTemperature = 30, AvgYieldPerHa = 6.5, SuitableSeasonId = 1, SeedPricePerHectareMdl = 2200, ProductPricePerTonMdl = 3500, LikeabilityModifier = 1.2, MinPh = 5.8, MaxPh = 7.0 },
            new Crop { Id = 4, Name = "Sunflower", OptimalSoilType = SoilType.Loamy, MinTemperature = 8, MaxTemperature = 30, AvgYieldPerHa = 3.0, SuitableSeasonId = 1, SeedPricePerHectareMdl = 2500, ProductPricePerTonMdl = 8000, LikeabilityModifier = 1.1, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 5, Name = "Rapeseed", OptimalSoilType = SoilType.Loamy, MinTemperature = 5, MaxTemperature = 25, AvgYieldPerHa = 3.2, SuitableSeasonId = 1, SeedPricePerHectareMdl = 1200, ProductPricePerTonMdl = 8500, LikeabilityModifier = 0.8, MinPh = 5.5, MaxPh = 7.0 },
            new Crop { Id = 6, Name = "Soybean", OptimalSoilType = SoilType.Loamy, MinTemperature = 10, MaxTemperature = 28, AvgYieldPerHa = 2.8, SuitableSeasonId = 1, SeedPricePerHectareMdl = 1400, ProductPricePerTonMdl = 9000, LikeabilityModifier = 0.7, MinPh = 6.0, MaxPh = 7.0 },
            new Crop { Id = 7, Name = "Peas", OptimalSoilType = SoilType.Loamy, MinTemperature = 5, MaxTemperature = 22, AvgYieldPerHa = 2.5, SuitableSeasonId = 1, SeedPricePerHectareMdl = 1000, ProductPricePerTonMdl = 4500, LikeabilityModifier = 0.6, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 8, Name = "Sugar Beet", OptimalSoilType = SoilType.Chernozem, MinTemperature = 6, MaxTemperature = 25, AvgYieldPerHa = 40, SuitableSeasonId = 1, SeedPricePerHectareMdl = 3000, ProductPricePerTonMdl = 800, LikeabilityModifier = 0.5, MinPh = 6.5, MaxPh = 8.0 },
            new Crop { Id = 9, Name = "Potato", OptimalSoilType = SoilType.Loamy, MinTemperature = 7, MaxTemperature = 22, AvgYieldPerHa = 25, SuitableSeasonId = 1, SeedPricePerHectareMdl = 15000, ProductPricePerTonMdl = 5000, LikeabilityModifier = 1.3, MinPh = 4.8, MaxPh = 6.5 },
            new Crop { Id = 10, Name = "Carrot", OptimalSoilType = SoilType.Loamy, MinTemperature = 5, MaxTemperature = 24, AvgYieldPerHa = 30, SuitableSeasonId = 1, SeedPricePerHectareMdl = 8000, ProductPricePerTonMdl = 6000, LikeabilityModifier = 1.1, MinPh = 5.5, MaxPh = 7.0 },
            new Crop { Id = 11, Name = "Apple", OptimalSoilType = SoilType.Loamy, MinTemperature = -20, MaxTemperature = 30, AvgYieldPerHa = 20, SuitableSeasonId = 3, SeedPricePerHectareMdl = 40000, ProductPricePerTonMdl = 8000, LikeabilityModifier = 1.5, MinPh = 5.5, MaxPh = 6.5 },
            new Crop { Id = 12, Name = "Plum", OptimalSoilType = SoilType.Loamy, MinTemperature = -18, MaxTemperature = 32, AvgYieldPerHa = 15, SuitableSeasonId = 3, SeedPricePerHectareMdl = 30000, ProductPricePerTonMdl = 10000, LikeabilityModifier = 1.2, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 13, Name = "Cherry", OptimalSoilType = SoilType.Loamy, MinTemperature = -15, MaxTemperature = 30, AvgYieldPerHa = 12, SuitableSeasonId = 3, SeedPricePerHectareMdl = 35000, ProductPricePerTonMdl = 18000, LikeabilityModifier = 1.3, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 14, Name = "Strawberry", OptimalSoilType = SoilType.Loamy, MinTemperature = 8, MaxTemperature = 28, AvgYieldPerHa = 18, SuitableSeasonId = 1, SeedPricePerHectareMdl = 60000, ProductPricePerTonMdl = 25000, LikeabilityModifier = 1.8, MinPh = 5.5, MaxPh = 6.8 },
            new Crop { Id = 15, Name = "Raspberry", OptimalSoilType = SoilType.Loamy, MinTemperature = 5, MaxTemperature = 26, AvgYieldPerHa = 10, SuitableSeasonId = 1, SeedPricePerHectareMdl = 45000, ProductPricePerTonMdl = 40000, LikeabilityModifier = 1.6, MinPh = 5.5, MaxPh = 6.5 },
            new Crop { Id = 16, Name = "Tomato", OptimalSoilType = SoilType.Loamy, MinTemperature = 12, MaxTemperature = 30, AvgYieldPerHa = 35, SuitableSeasonId = 1, SeedPricePerHectareMdl = 12000, ProductPricePerTonMdl = 8000, LikeabilityModifier = 1.4, MinPh = 6.0, MaxPh = 6.8 },
            new Crop { Id = 17, Name = "Cucumber", OptimalSoilType = SoilType.Loamy, MinTemperature = 14, MaxTemperature = 30, AvgYieldPerHa = 28, SuitableSeasonId = 1, SeedPricePerHectareMdl = 10000, ProductPricePerTonMdl = 7500, LikeabilityModifier = 1.2, MinPh = 5.5, MaxPh = 7.0 },
            new Crop { Id = 18, Name = "Pepper", OptimalSoilType = SoilType.Loamy, MinTemperature = 15, MaxTemperature = 32, AvgYieldPerHa = 25, SuitableSeasonId = 1, SeedPricePerHectareMdl = 15000, ProductPricePerTonMdl = 12000, LikeabilityModifier = 1.1, MinPh = 5.5, MaxPh = 7.0 },
            new Crop { Id = 19, Name = "Cabbage", OptimalSoilType = SoilType.Loamy, MinTemperature = 5, MaxTemperature = 22, AvgYieldPerHa = 40, SuitableSeasonId = 1, SeedPricePerHectareMdl = 5000, ProductPricePerTonMdl = 3500, LikeabilityModifier = 0.9, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 20, Name = "Watermelon", OptimalSoilType = SoilType.Loamy, MinTemperature = 18, MaxTemperature = 35, AvgYieldPerHa = 30, SuitableSeasonId = 1, SeedPricePerHectareMdl = 4000, ProductPricePerTonMdl = 4000, LikeabilityModifier = 1.0, MinPh = 5.5, MaxPh = 7.0 },
            new Crop { Id = 21, Name = "Melon", OptimalSoilType = SoilType.Loamy, MinTemperature = 18, MaxTemperature = 34, AvgYieldPerHa = 22, SuitableSeasonId = 1, SeedPricePerHectareMdl = 6000, ProductPricePerTonMdl = 5500, LikeabilityModifier = 1.1, MinPh = 6.0, MaxPh = 7.0 },
            new Crop { Id = 22, Name = "Pumpkin", OptimalSoilType = SoilType.Loamy, MinTemperature = 15, MaxTemperature = 30, AvgYieldPerHa = 25, SuitableSeasonId = 1, SeedPricePerHectareMdl = 3000, ProductPricePerTonMdl = 3500, LikeabilityModifier = 0.8, MinPh = 5.5, MaxPh = 7.5 },
            new Crop { Id = 23, Name = "Alfalfa", OptimalSoilType = SoilType.Chernozem, MinTemperature = 5, MaxTemperature = 28, AvgYieldPerHa = 8, SuitableSeasonId = 1, SeedPricePerHectareMdl = 2500, ProductPricePerTonMdl = 2000, LikeabilityModifier = 0.6, MinPh = 6.5, MaxPh = 8.0 },
            new Crop { Id = 24, Name = "Clover", OptimalSoilType = SoilType.Loamy, MinTemperature = 6, MaxTemperature = 25, AvgYieldPerHa = 7, SuitableSeasonId = 1, SeedPricePerHectareMdl = 2200, ProductPricePerTonMdl = 1800, LikeabilityModifier = 0.5, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 25, Name = "Flax", OptimalSoilType = SoilType.Loamy, MinTemperature = 8, MaxTemperature = 25, AvgYieldPerHa = 2.0, SuitableSeasonId = 1, SeedPricePerHectareMdl = 1500, ProductPricePerTonMdl = 9000, LikeabilityModifier = 0.4, MinPh = 6.0, MaxPh = 7.0 },
            new Crop { Id = 26, Name = "Hemp", OptimalSoilType = SoilType.Loamy, MinTemperature = 10, MaxTemperature = 30, AvgYieldPerHa = 2.5, SuitableSeasonId = 1, SeedPricePerHectareMdl = 2000, ProductPricePerTonMdl = 10000, LikeabilityModifier = 0.4, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 27, Name = "Onion", OptimalSoilType = SoilType.Loamy, MinTemperature = 8, MaxTemperature = 25, AvgYieldPerHa = 20, SuitableSeasonId = 1, SeedPricePerHectareMdl = 8000, ProductPricePerTonMdl = 7000, LikeabilityModifier = 1.0, MinPh = 6.0, MaxPh = 7.0 },
            new Crop { Id = 28, Name = "Garlic", OptimalSoilType = SoilType.Loamy, MinTemperature = 5, MaxTemperature = 24, AvgYieldPerHa = 10, SuitableSeasonId = 1, SeedPricePerHectareMdl = 12000, ProductPricePerTonMdl = 35000, LikeabilityModifier = 1.1, MinPh = 6.0, MaxPh = 7.5 },
            new Crop { Id = 29, Name = "Currant", OptimalSoilType = SoilType.Loamy, MinTemperature = -15, MaxTemperature = 28, AvgYieldPerHa = 8, SuitableSeasonId = 3, SeedPricePerHectareMdl = 20000, ProductPricePerTonMdl = 25000, LikeabilityModifier = 1.2, MinPh = 5.5, MaxPh = 7.0 },
            new Crop { Id = 30, Name = "Blueberry", OptimalSoilType = SoilType.Loamy, MinTemperature = -20, MaxTemperature = 26, AvgYieldPerHa = 7, SuitableSeasonId = 3, SeedPricePerHectareMdl = 80000, ProductPricePerTonMdl = 80000, LikeabilityModifier = 1.5, MinPh = 4.5, MaxPh = 5.5 }
        );

        // Seed many-to-many relationships between Crops and Cultures
        modelBuilder.Entity<Crop>()
            .HasMany(c => c.Cultures)
            .WithMany(cu => cu.Crops)
            .UsingEntity(j =>
            {
                j.ToTable("CropCultures");
                j.HasData(
                    new { CropsId = 1, CulturesId = 1 },   // Wheat - Cereals
                    new { CropsId = 2, CulturesId = 1 },   // Barley - Cereals
                    new { CropsId = 3, CulturesId = 1 },   // Corn - Cereals
                    new { CropsId = 4, CulturesId = 2 },   // Sunflower - Oilseeds
                    new { CropsId = 5, CulturesId = 2 },   // Rapeseed - Oilseeds
                    new { CropsId = 6, CulturesId = 3 },   // Soybean - Legumes
                    new { CropsId = 7, CulturesId = 3 },   // Peas - Legumes
                    new { CropsId = 8, CulturesId = 4 },   // Sugar Beet - Industrial Crops
                    new { CropsId = 8, CulturesId = 9 },   // Sugar Beet - Root Crops
                    new { CropsId = 9, CulturesId = 10 },  // Potato - Tuber Crops
                    new { CropsId = 10, CulturesId = 9 },  // Carrot - Root Crops
                    new { CropsId = 11, CulturesId = 7 },  // Apple - Fruits (Orchards)
                    new { CropsId = 12, CulturesId = 7 },  // Plum - Fruits (Orchards)
                    new { CropsId = 13, CulturesId = 7 },  // Cherry - Fruits (Orchards)
                    new { CropsId = 14, CulturesId = 8 },  // Strawberry - Berry Crops
                    new { CropsId = 15, CulturesId = 8 },  // Raspberry - Berry Crops
                    new { CropsId = 16, CulturesId = 5 },  // Tomato - Vegetables (Open Field)
                    new { CropsId = 17, CulturesId = 5 },  // Cucumber - Vegetables (Open Field)
                    new { CropsId = 18, CulturesId = 5 },  // Pepper - Vegetables (Open Field)
                    new { CropsId = 19, CulturesId = 5 },  // Cabbage - Vegetables (Open Field)
                    new { CropsId = 20, CulturesId = 11 }, // Watermelon - Melons and Gourds
                    new { CropsId = 21, CulturesId = 11 }, // Melon - Melons and Gourds
                    new { CropsId = 22, CulturesId = 11 }, // Pumpkin - Melons and Gourds
                    new { CropsId = 23, CulturesId = 12 }, // Alfalfa - Fodder Crops
                    new { CropsId = 24, CulturesId = 12 }, // Clover - Fodder Crops
                    new { CropsId = 24, CulturesId = 13 }, // Clover - Perennial Grasses
                    new { CropsId = 25, CulturesId = 15 }, // Flax - Technical Fiber Crops
                    new { CropsId = 26, CulturesId = 15 }, // Hemp - Technical Fiber Crops
                    new { CropsId = 27, CulturesId = 5 },  // Onion - Vegetables (Open Field)
                    new { CropsId = 28, CulturesId = 5 },  // Garlic - Vegetables (Open Field)
                    new { CropsId = 29, CulturesId = 8 },  // Currant - Berry Crops
                    new { CropsId = 30, CulturesId = 8 }   // Blueberry - Berry Crops
                );
            });
    }
}