using AfyaEats.Models;
using Microsoft.EntityFrameworkCore;

namespace AfyaEats.Data
{
    public class AfyaEatsContext : DbContext
    {
        public AfyaEatsContext(DbContextOptions<AfyaEatsContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<MealHistory> MealHistories { get; set; }
        public DbSet<MealPlan> MealPlans { get; set; }
        public DbSet<ShoppingList> ShoppingLists { get; set; }
        public DbSet<MealCategory> MealCategories { get; set; }
        public DbSet<DietaryPreference> DietaryPreferences { get; set; }
        public DbSet<ShoppingListItem> ShoppingListItems { get; set; }
        public DbSet<MealIngredient> MealIngredients { get; set; }
        public DbSet<PlannedMeal> PlannedMeals { get; set; }
        public DbSet<Role> Roles { get; set; } // Add DbSet for Role
        public DbSet<UserRole> UserRoles { get; set; } // Add DbSet for UserRole

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ... (Other configurations) ...

            modelBuilder.Entity<User>()
                .HasMany(u => u.UserRoles)
                .WithOne(ur => ur.User)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Role>()
                .HasMany(r => r.UserRoles)
                .WithOne(ur => ur.Role)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique(); // Enforce unique index for UserRole

            base.OnModelCreating(modelBuilder);
        }
    }
}