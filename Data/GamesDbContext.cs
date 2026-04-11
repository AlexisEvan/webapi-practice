using Microsoft.EntityFrameworkCore;
using webApi.Models;

namespace webApi.Data
{
    public class VideoGameDbContext : DbContext
    {
        public VideoGameDbContext(DbContextOptions<VideoGameDbContext> options)
            : base(options)
        {
        }

        public DbSet<VideoGame> VideoGames => Set<VideoGame>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VideoGame>().HasData(
                new VideoGame
                {
                    Id = 1,
                    Title = "Spider-Man 2",
                    Genre = "Action",
                    ReleaseDate = "20/10/2023",
                    Platform = "PS5"
                },
                new VideoGame
                {
                    Id = 2,
                    Title = "The Legend of Zelda: Breath of the Wild",
                    Genre = "Adventure",
                    ReleaseDate = "03/03/2017",
                    Platform = "Nintendo Switch"
                },
                new VideoGame
                {
                    Id = 3,
                    Title = "Elden Ring",
                    Genre = "Action RPG",
                    ReleaseDate = "25/02/2022",
                    Platform = "PS5"
                }
            );
        }
    }
}