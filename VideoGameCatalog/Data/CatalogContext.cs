using Microsoft.EntityFrameworkCore;
using VideoGameCatalog.Models;

namespace VideoGameCatalog.Data;

public class CatalogContext(DbContextOptions<CatalogContext> options) : DbContext(options)
{
    public DbSet<VideoGame> VideoGames { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VideoGame>()
            .Property(v => v.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VideoGame>().HasData(
            new VideoGame
            {
                Id = 1,
                Title = "Half-Life",
                Platform = "PC",
                Price = 1.99m,
                Status = PlayStatus.Played
            },
            new VideoGame
            {
                Id = 2,
                Title = "Mario Kart World",
                Platform = "Nintendo Switch 2",
                Price = 79.99m,
                Status = PlayStatus.WillPlay
            },
            new VideoGame
            {
                Id = 3,
                Title = "Pokemon GO",
                Platform = "iOS",
                Price = 0.00m,
                Status = PlayStatus.Playing
            },
            new VideoGame
            {
                Id = 4,
                Title = "Call of Duty: Advanced Warfare",
                Platform = "Xbox One",
                Price = 2.99m,
                Status = PlayStatus.Played
            },
            new VideoGame
            {
                Id = 5,
                Title = "Minecraft",
                Platform = "PC",
                Price = 29.99m,
                Status = PlayStatus.Playing
            },
            new VideoGame
            {
                Id = 6,
                Title = "The Legend of Zelda: Breath of the Wild",
                Platform = "Nintendo Switch",
                Price = 59.99m,
                Status = PlayStatus.Played
            },
            new VideoGame
            {
                Id = 7,
                Title = "Elden Ring",
                Platform = "PC",
                Price = 49.99m,
                Status = PlayStatus.Playing
            },
            new VideoGame
            {
                Id = 8,
                Title = "God of War Ragnarök",
                Platform = "PlayStation 5",
                Price = 69.99m,
                Status = PlayStatus.WillPlay
            },
            new VideoGame
            {
                Id = 9,
                Title = "Stardew Valley",
                Platform = "PC",
                Price = 14.99m,
                Status = PlayStatus.Played
            },
            new VideoGame
            {
                Id = 10,
                Title = "Halo Infinite",
                Platform = "Xbox Series X",
                Price = 59.99m,
                Status = PlayStatus.WillPlay
            }
        );
    }
}
