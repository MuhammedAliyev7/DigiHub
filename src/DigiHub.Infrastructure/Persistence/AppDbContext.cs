using DigiHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DigiHub.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<ProductReview> Reviews => Set<ProductReview>();
    public DbSet<ProductQuestion> Questions => Set<ProductQuestion>();
    public DbSet<ProductAnswer> Answers => Set<ProductAnswer>();
    public DbSet<PcBuild> Builds => Set<PcBuild>();
    public DbSet<PcBuildItem> BuildItems => Set<PcBuildItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<AppUser>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Brand>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Product>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Discount>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ProductReview>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ProductQuestion>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ProductAnswer>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<PcBuild>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<PcBuildItem>().HasQueryFilter(x => !x.IsDeleted);

        base.OnModelCreating(modelBuilder);
    }
}
