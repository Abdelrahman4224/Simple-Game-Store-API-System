using GameStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data;

//the actual database
public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<Genre> Genre => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) //this is a built in method that i overriden so that i can fill the genre table because it is constante anyway but it is only used to populate small and simple data
                                                                       //need to add to data migrations in after modification
    {
        modelBuilder.Entity<Genre>().HasData(

            new Genre { Id = 1, Name = "Action" },
            new Genre { Id = 2, Name = "Adventure" },
            new Genre { Id = 3, Name = "RPG" },
            new Genre { Id = 4, Name = "Strategy" },
            new Genre { Id = 5, Name = "Puzzle" }

        );
    }


}