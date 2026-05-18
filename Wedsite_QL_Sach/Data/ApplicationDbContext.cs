using Microsoft.EntityFrameworkCore;
using Wedsite_QL_Sach.Models;
namespace Wedsite_QL_Sach.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed dữ liệu mẫu
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Sách tiếng Anh", Slug = "sach-tieng-anh", Icon = "🇬🇧" },
                new Category { Id = 2, Name = "Sách tiếng Nga", Slug = "sach-tieng-nga", Icon = "🇷🇺" },
                new Category { Id = 3, Name = "Sách tiếng Đức", Slug = "sach-tieng-duc", Icon = "🇩🇪" }
                
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Title = "Английская грамматика в действии",
                    Author = "Raymond Murphy",
                    Price = 49000,
                    Language = "Тьенг Ань",
                    CategoryId = 1,
                    CoverImage = "/images/eng-grammar.jpg",
                    IsFeatured = true,
                    Description = "Самый известный в мире учебник английской грамматики."
                },
                new Product
                {
                    Id = 2,
                    Title = "Русский язык для начинающих",
                    Author = "Anna Ivanova",
                    Price = 59000,
                    Language = "Русский",
                    CategoryId = 2,
                    CoverImage = "/images/russian-basic.jpg",
                    IsFeatured = true,
                    Description = "Основы русского языка для начинающих"
                },
                new Product
                {
                    Id = 3,
                    Title = "Русский язык для начинающих",
                    Author = "Anna Ivanova",
                    Price = 59000,
                    Language = "Русский",
                    CategoryId = 2,
                    CoverImage = "/images/russian-basic.jpg",
                    IsFeatured = true,
                    Description = "Основы русского языка для начинающих"
                },
                new Product
                {
                    Id = 4,
                    Title = "Русский язык для начинающих",
                    Author = "Anna Ivanova",
                    Price = 59000,
                    Language = "Русский",
                    CategoryId = 2,
                    CoverImage = "/images/russian-basic.jpg",
                    IsFeatured = true,
                    Description = "Основы русского языка для начинающих"
                }
            );
        }

    }
}
