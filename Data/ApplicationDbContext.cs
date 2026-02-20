using Microsoft.EntityFrameworkCore;
using Basis.Models;

namespace Basis.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<UserResult> UserResults { get; set; }
        public DbSet<UserStats> UserStats { get; set; }
        public DbSet<ShopItem> ShopItems { get; set; }
        public DbSet<UserInventory> UserInventories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Stats)
                .WithOne(s => s.User)
                .HasForeignKey<UserStats>(s => s.UserId);

            modelBuilder.Entity<UserInventory>()
                .HasOne(ui => ui.User)
                .WithMany(u => u.Inventory)
                .HasForeignKey(ui => ui.UserId);

            modelBuilder.Entity<UserInventory>()
                .HasOne(ui => ui.ShopItem)
                .WithMany()
                .HasForeignKey(ui => ui.ShopItemId);


            modelBuilder.Entity<Question>()
                .HasIndex(q => q.CategoryId);

            modelBuilder.Entity<Answer>()
                .HasIndex(a => a.QuestionId);

            modelBuilder.Entity<UserResult>()
                .HasIndex(r => r.UserId);

            modelBuilder.Entity<UserResult>()
                .HasIndex(r => r.QuestionId);


            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Title = "Математика" },
                new Category { Id = 2, Title = "Логика" }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, Text = "15 + 57 ?", CategoryId = 1 },
                new Question { Id = 2, Text = "13 * 3 ?", CategoryId = 1 },
                new Question { Id = 3, Text = "Що зайве: Яблуко, М'яч, Груша ?", CategoryId = 2 }
            );

            modelBuilder.Entity<Answer>().HasData(
                new Answer { Id = 1, Text = "62", IsCorrect = false, QuestionId = 1 },
                new Answer { Id = 2, Text = "83", IsCorrect = false, QuestionId = 1 },
                new Answer { Id = 3, Text = "72", IsCorrect = true, QuestionId = 1 },


                new Answer { Id = 4, Text = "49", IsCorrect = false, QuestionId = 2 },
                new Answer { Id = 5, Text = "39", IsCorrect = true, QuestionId = 2 },
                new Answer { Id = 6, Text = "37", IsCorrect = false, QuestionId = 2 },

                new Answer { Id = 7, Text = "М'яч", IsCorrect = true, QuestionId = 3 },
                new Answer { Id = 8, Text = "Яблуко", IsCorrect = false, QuestionId = 3 },
                new Answer { Id = 9, Text = "Груша", IsCorrect = false, QuestionId = 3 }
            );

            modelBuilder.Entity<User>().HasData(
                 new User
                 {
                     Id = 1,
                     Name = "TestUser",
                     Email = "test@test.com",
                     PasswordHash = "temp"
                 }
             );

            modelBuilder.Entity<UserStats>().HasData(
                new UserStats
                {
                    Id = 1,
                    UserId = 1,
                    Level = 1,
                    Coins = 0,
                    CurrentHearts = 5,
                    MaxHearts = 5,
                    TotalCorrectAnswers = 0,
                    TotalWrongAnswers = 0
                }
            );

            modelBuilder.Entity<ShopItem>().HasData(
                new ShopItem
                {
                    Id = 1,
                    Type = "Heart",
                    Name = "Відновити серця",
                    Description = "Повністю відновлює всі життя",
                    Price = 100
                }
            );

        }

    }
}
