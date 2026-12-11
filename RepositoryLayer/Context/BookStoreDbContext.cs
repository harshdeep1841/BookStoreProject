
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

    public DbSet<PasswordResetToken> PasswordResetTokens =>
        Set<PasswordResetToken>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<PaymentItem> PaymentItems => Set<PaymentItem>();

    public DbSet<Role> Roles => Set<Role>();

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

            // User - Role relationship
            entity.HasOne(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");

            entity.HasKey(role => role.Id);

            entity.Property(role => role.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(role => role.Name)
                .IsUnique();

            entity.HasData(
                new Role { Id = 1, Name = "User" },
                new Role { Id = 2, Name = "Admin" }
            );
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

        // Password reset token configuration
        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.ToTable("PasswordResetTokens");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(64);

            entity.HasIndex(x => x.TokenHash)
                .IsUnique();

            entity.Property(x => x.CreatedAt).IsRequired();
            entity.Property(x => x.ExpiresAt).IsRequired();

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Cart configuration
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.ToTable("Carts");

            entity.HasKey(cart => cart.Id);

            entity.HasIndex(cart => cart.UserId)
                .IsUnique();

            entity.HasOne(cart => cart.User)
                .WithOne()
                .HasForeignKey<Cart>(cart => cart.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(cart => cart.CreatedAt).IsRequired();
            entity.Property(cart => cart.UpdatedAt).IsRequired();
        });

        // CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(item => item.Id);

            entity.HasIndex(item => new { item.CartId, item.BookId })
                .IsUnique();

            entity.Property(item => item.UnitPrice)
                .HasPrecision(10, 2)
                .IsRequired();

            entity.Property(item => item.Quantity)
                .IsRequired();

            entity.HasOne(item => item.Cart)
                .WithMany(cart => cart.Items)
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Book)
                .WithMany()
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");

            entity.HasKey(payment => payment.Id);

            entity.Property(payment => payment.Amount)
                .HasPrecision(10, 2)
                .IsRequired();

            entity.Property(payment => payment.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(payment => payment.PaymentMethod)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(payment => payment.TransactionReference)
                .HasMaxLength(100);

            entity.Property(payment => payment.CreatedAt)
                .IsRequired();

            entity.HasIndex(payment => payment.UserId);

            entity.HasIndex(payment => payment.TransactionReference)
                .IsUnique()
                .HasFilter("\"TransactionReference\" IS NOT NULL");

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(payment => payment.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(payment => payment.Items)
                .WithOne(item => item.Payment)
                .HasForeignKey(item => item.PaymentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PaymentItem configuration
        modelBuilder.Entity<PaymentItem>(entity =>
        {
            entity.ToTable("PaymentItems");

            entity.HasKey(item => item.Id);

            entity.Property(item => item.BookTitle)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(item => item.UnitPrice)
                .HasPrecision(10, 2)
                .IsRequired();

            entity.Property(item => item.Quantity)
                .IsRequired();

            entity.HasIndex(item => item.PaymentId);
        });
    }
}
