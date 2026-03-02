using AgriSense.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Configurations
{
    public class DbConfiguration
    {
        public static void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasIndex(x => x.Email)
                    .IsUnique();

                entity.Property(x => x.Role)
                    .HasConversion<int>();

                entity.HasMany(x => x.LandPlots)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId);

                entity.HasMany(x => x.YieldPredictions)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId);

                entity.HasMany(x => x.ChatMessages)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId);
            });
        }
        public static void ConfigureLocality(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Locality>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.Region)
                    .HasMaxLength(150);

                entity.Property(x => x.AverageSoilFertility)
                    .IsRequired();

                entity.HasMany(x => x.LandPlots)
                    .WithOne(x => x.Locality)
                    .HasForeignKey(x => x.LocalityId);
            });
        }
        public static void ConfigureLandPlot(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LandPlot>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.SoilType)
                    .HasConversion<int>();

                entity.Property(x => x.AreaHectares)
                    .IsRequired();

                entity.HasOne(x => x.User)
                    .WithMany(x => x.LandPlots)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Locality)
                    .WithMany(x => x.LandPlots)
                    .HasForeignKey(x => x.LocalityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
        public static void ConfigureCrop(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Crop>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.OptimalSoilType)
                    .HasConversion<int>();

                entity.HasOne(x => x.SuitableSeason)
                    .WithMany()
                    .HasForeignKey(x => x.SuitableSeasonId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.YieldPredictions)
                    .WithOne(x => x.Crop)
                    .HasForeignKey(x => x.CropId);
            });
        }
        public static void ConfigureSeason(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Season>(entity =>
            {
                entity.HasKey(x => x.Id);
                
                entity.Property(x => x.Id)
                    .ValueGeneratedNever();

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(x => x.AverageTemperature)
                    .IsRequired();
            });
        }
        public static void ConfigureYieldPrediction(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<YieldPrediction>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.User)
                    .WithMany(x => x.YieldPredictions)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.LandPlot)
                    .WithMany()
                    .HasForeignKey(x => x.LandPlotId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Crop)
                    .WithMany(x => x.YieldPredictions)
                    .HasForeignKey(x => x.CropId);

                entity.HasOne(x => x.Season)
                    .WithMany()
                    .HasForeignKey(x => x.SeasonId);
            });
        }
        public static void ConfigureAiRecommendation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AiRecommendation>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Prompt)
                    .IsRequired();

                entity.Property(x => x.Response)
                    .IsRequired();

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId);

                entity.HasOne(x => x.Crop)
                    .WithMany()
                    .HasForeignKey(x => x.CropId);

                entity.HasOne(x => x.Locality)
                    .WithMany()
                    .HasForeignKey(x => x.LocalityId);
            });
        }
        public static void ConfigureChatMessage(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Sender)
                    .HasConversion<int>();

                entity.Property(x => x.Message)
                    .IsRequired();

                entity.HasOne(x => x.User)
                    .WithMany(x => x.ChatMessages)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        public static void ConfigureCulture(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Culture>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.Description)
                    .HasMaxLength(500);
            });
        }
    }
}
