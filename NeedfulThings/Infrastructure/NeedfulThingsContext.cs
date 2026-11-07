using NeedfulThings.Domain.Entities;
using NeedfulThings.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace NeedfulThings.Infrastructure;

public class NeedfulThingsContext(DbContextOptions<NeedfulThingsContext> options) : DbContext(options)
{
    public DbSet<WeatherForecast> WeatherForecasts { get; set; } = null!;
    public DbSet<Region> Regions { get; set; } = null!;
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Caddy> Caddies { get; set; } = null!;
    public DbSet<CaddyItem> CaddyItems { get; set; } = null!;
    public DbSet<Seller> Sellers { get; set; } = null!;
    public DbSet<SellerItem> SellerItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new WeatherForecastConfiguration());
        modelBuilder.ApplyConfiguration(new RegionConfiguration());
        modelBuilder.ApplyConfiguration(new SellerItemConfiguration());
        modelBuilder.ApplyConfiguration(new SubjectConfiguration());
        modelBuilder.ApplyConfiguration(new AuthorConfiguration());
        modelBuilder.ApplyConfiguration(new BookConfiguration());
        modelBuilder.ApplyConfiguration(new ClientConfiguration());
        modelBuilder.ApplyConfiguration(new CaddyConfiguration());
        modelBuilder.ApplyConfiguration(new CaddyItemConfiguration());
        modelBuilder.ApplyConfiguration(new SellerConfiguration());
    }
}
