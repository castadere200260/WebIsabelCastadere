using IsabelCastadere.Domain.Entities;
using IsabelCastadere.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Infrastructure.Persistence;

public sealed class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
    : IdentityDbContext<AdminUser, IdentityRole, string>(options)
{
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Photography> Photographies => Set<Photography>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<ContentBlock> ContentBlocks => Set<ContentBlock>();
    public DbSet<ArtistProfile> ArtistProfiles => Set<ArtistProfile>();
    public DbSet<NavigationItem> NavigationItems => Set<NavigationItem>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
    public DbSet<NewsEvent> NewsEvents => Set<NewsEvent>();
    public DbSet<NewsEventImage> NewsEventImages => Set<NewsEventImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Collection>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Name).HasMaxLength(160).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(180).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.CoverImagePath).HasMaxLength(500);
        });

        modelBuilder.Entity<Photography>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Title).HasMaxLength(180).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(200).IsRequired();
            e.Property(x => x.ImagePath).HasMaxLength(500).IsRequired();
            e.Property(x => x.AltText).HasMaxLength(300);
            e.HasOne(x => x.Collection).WithMany(x => x.Photographies)
                .HasForeignKey(x => x.CollectionId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ContactMessage>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Email).HasMaxLength(254).IsRequired();
            e.Property(x => x.Subject).HasMaxLength(180).IsRequired();
            e.Property(x => x.Message).HasMaxLength(5000).IsRequired();
        });

        modelBuilder.Entity<ContentBlock>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.PageKey, x.SectionKey }).IsUnique();
            e.Property(x => x.PageKey).HasMaxLength(80).IsRequired();
            e.Property(x => x.SectionKey).HasMaxLength(100).IsRequired();
            e.Property(x => x.Title).HasMaxLength(240).IsRequired();
            e.Property(x => x.Body).HasColumnType("text");
            e.Property(x => x.ImagePath).HasMaxLength(500);
        });

        modelBuilder.Entity<ArtistProfile>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.DisplayName).HasMaxLength(160).IsRequired();
            e.Property(x => x.Tagline).HasMaxLength(300);
            e.Property(x => x.Biography).HasColumnType("text");
            e.Property(x => x.PortraitPath).HasMaxLength(500);
            e.Property(x => x.ContactEmail).HasMaxLength(254);
            e.Property(x => x.ContactPhone).HasMaxLength(50);
            e.Property(x => x.Location).HasMaxLength(160);
            e.Property(x => x.InstagramUrl).HasMaxLength(500);
            e.Property(x => x.FacebookUrl).HasMaxLength(500);
            e.Property(x => x.WebsiteUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<NavigationItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Label).HasMaxLength(100).IsRequired();
            e.Property(x => x.Url).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<SiteSetting>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Key).IsUnique();
            e.Property(x => x.Key).HasMaxLength(120).IsRequired();
            e.Property(x => x.Value).HasColumnType("text").IsRequired();
            e.Property(x => x.Description).HasMaxLength(300);
        });

        modelBuilder.Entity<MediaAsset>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            e.Property(x => x.RelativePath).HasMaxLength(500).IsRequired();
            e.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
            e.Property(x => x.AltText).HasMaxLength(300);
        });

        modelBuilder.Entity<NewsEvent>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Slug).IsUnique();
            e.HasIndex(x => new { x.IsPublished, x.PublishedAt });
            e.HasIndex(x => x.Kind);
            e.Property(x => x.Title).HasMaxLength(180).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(200).IsRequired();
            e.Property(x => x.Kind).HasMaxLength(20).IsRequired();
            e.Property(x => x.Summary).HasMaxLength(600);
            e.Property(x => x.Body).HasColumnType("text").IsRequired();
            e.Property(x => x.ImagePath).HasMaxLength(500);
            e.Property(x => x.AltText).HasMaxLength(300);
            e.Property(x => x.Location).HasMaxLength(180);
            e.Property(x => x.WebsiteUrl).HasMaxLength(500);
            e.Property(x => x.FacebookUrl).HasMaxLength(500);
            e.Property(x => x.InstagramUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<NewsEventImage>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.NewsEventId, x.SortOrder });
            e.Property(x => x.ImagePath).HasMaxLength(500).IsRequired();
            e.Property(x => x.AltText).HasMaxLength(300);
            e.HasOne(x => x.NewsEvent).WithMany(x => x.Images)
                .HasForeignKey(x => x.NewsEventId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}