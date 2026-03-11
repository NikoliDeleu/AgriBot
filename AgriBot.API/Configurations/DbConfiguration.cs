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

                entity.HasMany(x => x.YieldPredictions)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId);

                entity.HasMany(x => x.ChatMessages)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId);

                entity.HasMany(x => x.History)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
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

                entity.HasMany(x => x.YieldPredictions)
                    .WithOne(x => x.Locality)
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

                entity.Property(x => x.SeedPricePerHectareMdl)
                    .HasPrecision(10, 2);

                entity.Property(x => x.ProductPricePerTonMdl)
                    .HasPrecision(10, 2);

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

                entity.Property(x => x.SoilTypeId)
                    .IsRequired();

                entity.HasOne(x => x.User)
                    .WithMany(x => x.YieldPredictions)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Crop)
                    .WithMany(x => x.YieldPredictions)
                    .HasForeignKey(x => x.CropId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Locality)
                    .WithMany(x => x.YieldPredictions)
                    .HasForeignKey(x => x.LocalityId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Season)
                    .WithMany()
                    .HasForeignKey(x => x.SeasonId)
                    .OnDelete(DeleteBehavior.Restrict);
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

        public static void ConfigureUserHistory(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserHistory>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.ActionType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(x => x.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(x => x.RelatedType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(x => x.AdditionalData)
                    .HasMaxLength(2000);

                entity.HasOne(x => x.User)
                    .WithMany(x => x.History)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.UserId)
                    .IsUnique(false);

                entity.HasIndex(x => x.CreatedAt)
                    .IsUnique(false);
            });
        }

        public static void ConfigureEmailNotificationJob(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmailNotificationJob>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.EmailTo)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.Subject)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(x => x.Body)
                    .IsRequired()
                    .HasMaxLength(2000);

                entity.Property(x => x.IsSent)
                    .IsRequired();

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.ScheduledFor)
                    .IsUnique(false);

                entity.HasIndex(x => x.IsSent)
                    .IsUnique(false);
            });
        }
    }
}
