
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SimpleCRM.Infrastructure.Persistence.Configurations;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<CustomerRequest> CustomerRequests =>
        Set<CustomerRequest>();

    public DbSet<RequestComment> RequestComments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Identity user configuration
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(x => x.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(x => x.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasIndex(x => x.IsActive);
        });



        // Apply entity configurations
        builder.ApplyConfiguration(new CustomerConfiguration());

        builder.ApplyConfiguration(new CustomerRequestConfiguration());

        builder.ApplyConfiguration(new RequestCommentConfiguration());
    }
}
