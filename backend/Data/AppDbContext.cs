using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<PrintOrder> PrintOrders => Set<PrintOrder>();
    public DbSet<ProductType> ProductTypes => Set<ProductType>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.ToTable("product_types");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.Name).IsUnique();

            entity.HasData(
                new ProductType { Id = 1, Name = "Рекламные буклеты" },
                new ProductType { Id = 2, Name = "Визитки" }
            );
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Login)
                .HasColumnName("login")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Role)
                .HasColumnName("role")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                 .HasMaxLength(500)
                 .IsRequired();

            entity.HasIndex(x => x.Login).IsUnique();

            entity.HasData(
                new AppUser
                {
                    Id = 1,
                    Name = "Анна Смирнова",
                    Login = "manager",
                    Role = "Manager",
                    PasswordHash = "",
                },
                new AppUser
                {
                    Id = 2,
                    Name = "Иван Петров",
                    Login = "printer",
                    Role = "Printer",
                    PasswordHash = "",
                }
            );
        });

        modelBuilder.Entity<PrintOrder>(entity =>
        {
            entity.ToTable("print_orders", table =>
            {
                table.HasCheckConstraint(
                    "print_orders_title_check",
                    "char_length(title) BETWEEN 5 AND 80");

                table.HasCheckConstraint(
                    "print_orders_description_check",
                    "char_length(description) BETWEEN 10 AND 500");

                table.HasCheckConstraint(
                    "print_orders_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Number)
                .HasColumnName("number")
                .IsRequired();

            entity.Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.ProductTypeId)
                .HasColumnName("product_type_id");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp without time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(x => x.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.HasIndex(x => x.Number).IsUnique();
            entity.HasIndex(x => x.Status)
                .HasDatabaseName("print_orders_status_idx");
            entity.HasIndex(x => x.ProductTypeId)
                .HasDatabaseName("print_orders_product_type_id_idx");

            entity.HasOne<ProductType>()
                .WithMany()
                .HasForeignKey(x => x.ProductTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
