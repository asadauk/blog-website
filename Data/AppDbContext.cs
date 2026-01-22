using Fitness_Info.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Info.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology", Description = "Tech posts" },
                new Category { Id = 2, Name = "Health", Description ="tech helath" },
                new Category { Id = 3, Name = "LifeStyle", Description = "tech lifestyle" }
                );
            modelBuilder.Entity<Post>().HasData(
                new Post
                {
                    Id = 1,
                    Title = "tech post",
                    Content = "content of info",
                    Author = "jaffer estem",
                    PublishedDate = new DateTime(2025, 5, 23),
                    categoryId = 1,
                    FeatureImagePath = "tch_image.png",
                },
                 new Post
                 {
                     Id = 2,
                     Title = "helth post",
                     Content = "content of helth info",
                     Author = "jony bressto",
                     PublishedDate = new DateTime(2025, 5, 23),
                     categoryId = 2,
                     FeatureImagePath = "helt_image.png",
                 },
                  new Post
                  {
                      Id = 3,
                      Title = "lifestyle post",
                      Content = "content of lifestyle info",
                      Author = "donld do",
                      PublishedDate = new DateTime(2025, 5, 23),
                      categoryId = 3,
                      FeatureImagePath = "life_image.png",
                  }
                );
        }
    }
}
