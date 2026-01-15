using LettersForYou.Models;
using Microsoft.EntityFrameworkCore;

namespace LettersForYou.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology" },
                new Category { Id = 2, Name = "Health", Description = "Posts related to health and wellness." },
                new Category { Id = 3, Name = "LifeStyle", Description = "Posts about lifestyle experiences and tips." }
            );

            modelBuilder.Entity<Post>().HasData(
                new Post
                {
                    Id = 1,
                    Title = "The Rise of AI in Everyday Life",
                    Content = "Artificial Intelligence (AI) is becoming increasingly prevalent in our daily lives, from virtual assistants to personalized recommendations. This post explores the various applications of AI and its impact on society.",
                    Author = "John Doe",
                    FeatureImagePath = "/images/ai.jpg",
                    PublishedDate = new DateTime(2025, 1, 1),
                    CategoryId = 1
                },
                new Post
                {
                    Id = 2,
                    Title = "10 Tips for a Healthier Lifestyle",
                    Content = "Maintaining a healthy lifestyle is essential for overall well-being. Here are ten practical tips to help you lead a healthier life, including balanced nutrition, regular exercise, and stress management.",
                    Author = "Jane Smith",
                    FeatureImagePath = "/images/health.jpg",
                    PublishedDate = new DateTime(2025, 1, 1),
                    CategoryId = 2
                },
                new Post
                {
                    Id = 3,
                    Title = "Exploring Minimalist Living",
                    Content = "Minimalist living is a lifestyle choice that emphasizes simplicity and intentionality. This post delves into the benefits of minimalist living and provides practical advice on how to declutter your life.",
                    Author = "Emily Johnson",
                    FeatureImagePath = "/images/minimalism.jpg",
                    PublishedDate = new DateTime(2025, 1, 1),
                    CategoryId = 3
                }
            );
        }
    }
}
