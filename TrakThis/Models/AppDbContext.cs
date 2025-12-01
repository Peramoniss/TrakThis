using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TrakThis.Models;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ListModel> Lists { get; set; }
    public DbSet<ListItemModel> ListItems { get; set; }
    public DbSet<UserModel> SiteUsers { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure UserModel
         modelBuilder.Entity<UserModel>()
            .HasMany(u => u.Lists) // A user can have many lists
            .WithOne(l => l.Owner) // A list has one owner (UserModel)
            .HasForeignKey(l => l.OwnerId) // Foreign key is OwnerId in ListModel
            .OnDelete(DeleteBehavior.Cascade); // When user is deleted, delete all their lists

        // Configure ListModel
        modelBuilder.Entity<ListModel>()
            .HasMany(l => l.ListItems)  // A list can have many items
            .WithOne(li => li.OwningList) // Each list item is owned by one list
            .HasForeignKey(li => li.OwningListId) // Foreign key is OwningListId in ListItemModel
            .OnDelete(DeleteBehavior.Cascade); // Delete all Items after deleting the List

        // Optional, but it's mapping to database tables with custom names
        modelBuilder.Entity<UserModel>().ToTable("Users");
        modelBuilder.Entity<ListModel>().ToTable("Lists");
        modelBuilder.Entity<ListItemModel>().ToTable("ListItems");

    }
}
