using IsabelCastadere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace IsabelCastadere.Infrastructure.Persistence;
public sealed class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options) : DbContext(options)
{
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Photography> Photographies => Set<Photography>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Collection>(e => { e.HasKey(x => x.Id); e.HasIndex(x => x.Slug).IsUnique(); e.Property(x => x.Name).HasMaxLength(160).IsRequired(); e.Property(x => x.Slug).HasMaxLength(180).IsRequired(); e.Property(x => x.Description).HasMaxLength(2000); });
        modelBuilder.Entity<Photography>(e => { e.HasKey(x => x.Id); e.HasIndex(x => x.Slug).IsUnique(); e.Property(x => x.Title).HasMaxLength(180).IsRequired(); e.Property(x => x.Slug).HasMaxLength(200).IsRequired(); e.Property(x => x.ImagePath).HasMaxLength(500).IsRequired(); e.HasOne(x => x.Collection).WithMany(x => x.Photographies).HasForeignKey(x => x.CollectionId).OnDelete(DeleteBehavior.SetNull); });
        modelBuilder.Entity<ContactMessage>(e => { e.HasKey(x => x.Id); e.Property(x => x.Name).HasMaxLength(120).IsRequired(); e.Property(x => x.Email).HasMaxLength(254).IsRequired(); e.Property(x => x.Subject).HasMaxLength(180).IsRequired(); e.Property(x => x.Message).HasMaxLength(5000).IsRequired(); });
    }
}