using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace RepositoryLayer.Context;

public class BookStoreDbContext : DbContext
{
    public BookStoreDbContext(
        DbContextOptions<BookStoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);

            entity.Property(user => user.FullName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(user => user.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasIndex(user => user.Email)
                .IsUnique();

            entity.Property(user => user.PasswordHash)
                .IsRequired();

            entity.Property(user => user.MobileNumber)
                .IsRequired()
                .HasMaxLength(20);
        });

        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(book => book.Id);

            entity.HasIndex(book => book.ISBN)
                .IsUnique();

            entity.Property(book => book.ISBN)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(book => book.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(book => book.Author)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(book => book.Price)
                .HasPrecision(10, 2);

            entity.Property(book => book.OriginalPrice)
                .HasPrecision(10, 2);

            entity.Property(book => book.Genre)
                .IsRequired()
                .HasMaxLength(100);
        });
    }
}