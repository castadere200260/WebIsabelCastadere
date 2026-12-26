using IsabelCastadere.Domain.Entities;
using IsabelCastadere.Infrastructure.Identity;
using IsabelCastadere.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IsabelCastadere.Infrastructure;

public static class SiteInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var db = services.GetRequiredService<PortfolioDbContext>();
        await SeedSiteContentAsync(db, cancellationToken);

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AdminUser>>();

        foreach (var role in new[] { "Admin", "Editor" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Impossible de créer le rôle {role}: {string.Join(", ", result.Errors.Select(x => x.Description))}");
            }
        }

        var email = Environment.GetEnvironmentVariable("ADMIN_EMAIL") ?? configuration["Admin:Email"];
        var password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? configuration["Admin:Password"];
        var resetExistingAdmin = bool.TryParse(
            Environment.GetEnvironmentVariable("ADMIN_RESET_PASSWORD") ?? configuration["Admin:ResetPassword"],
            out var resetFlag) && resetFlag;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            if (resetExistingAdmin)
                throw new InvalidOperationException("Réinitialisation impossible : ADMIN_EMAIL et ADMIN_PASSWORD doivent être définis.");
            
            logger.LogWarning("Aucun compte administrateur initial n'a été créé. Définir ADMIN_EMAIL et ADMIN_PASSWORD avant le premier démarrage.");
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new AdminUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = "Administrateur",
                IsActive = true
            };

            var createResult = await userManager.CreateAsync(admin, password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException($"Impossible de créer le compte administrateur: {string.Join(", ", createResult.Errors.Select(x => x.Description))}");

            logger.LogInformation("Compte administrateur créé pour {AdminEmail}.", email);
        }
        else if (resetExistingAdmin)
        {
            var resetToken = await userManager.GeneratePasswordResetTokenAsync(admin);
            var resetResult = await userManager.ResetPasswordAsync(admin, resetToken, password);
            if (!resetResult.Succeeded)
                throw new InvalidOperationException($"Impossible de réinitialiser le mot de passe: {string.Join(", ", resetResult.Errors.Select(x => x.Description))}");

            admin.IsActive = true;
            admin.LockoutEnd = null;
            admin.AccessFailedCount = 0;
            var updateResult = await userManager.UpdateAsync(admin);
            if (!updateResult.Succeeded)
                throw new InvalidOperationException($"Impossible de réactiver le compte administrateur: {string.Join(", ", updateResult.Errors.Select(x => x.Description))}");

            logger.LogWarning("Mot de passe administrateur réinitialisé pour {AdminEmail}. Retirer immédiatement ADMIN_RESET_PASSWORD après cette opération.", email);
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            if (!roleResult.Succeeded)
                throw new InvalidOperationException($"Impossible d'attribuer le rôle Admin: {string.Join(", ", roleResult.Errors.Select(x => x.Description))}");
        }
    }

    private static async Task SeedSiteContentAsync(PortfolioDbContext db, CancellationToken cancellationToken)
    {
        if (!await db.ArtistProfiles.AnyAsync(cancellationToken))
        {
            db.ArtistProfiles.Add(new ArtistProfile
            {
                DisplayName = "Isabel Castadere",
                Tagline = "Photographie · Art · Émotion",
                Biography = "Photographier, c’est prendre le temps de regarder. Chercher la lumière, saisir une émotion, raconter une histoire sans avoir besoin de mots.",
                PortraitPath = "/images/artist/isabel-portrait.webp"
            });
        }

        var defaults = new[]
        {
            new ContentBlock { PageKey = "home", SectionKey = "hero", Title = "PHOTOGRAPHIE · ART · ÉMOTION", Body = "Capturer la beauté du monde dans toute sa sensibilité.", ImagePath = "/images/hero/hero-home.webp", SortOrder = 10 },
            new ContentBlock { PageKey = "home", SectionKey = "hero-cta", Title = "Découvrir les galeries", SortOrder = 15 },
            new ContentBlock { PageKey = "home", SectionKey = "portfolio", Title = "Un regard, des histoires.", Body = "Explorer les univers photographiques.", SortOrder = 20 },
            new ContentBlock { PageKey = "home", SectionKey = "artist", Title = "02 / L’ARTISTE", Body = "Photographier, c’est prendre le temps de regarder. Chercher la lumière, saisir une émotion, raconter une histoire sans avoir besoin de mots.", SortOrder = 30 },
            new ContentBlock { PageKey = "home", SectionKey = "artist-cta", Title = "Découvrir mon univers", SortOrder = 35 },
            new ContentBlock { PageKey = "home", SectionKey = "quote", Title = "LA PHOTOGRAPHIE COMME LANGAGE", Body = "« La beauté se révèle à celui qui prend le temps de regarder. »", SortOrder = 40 },
            new ContentBlock { PageKey = "gallery", SectionKey = "intro", Title = "Les galeries.", Body = "Des fragments de lumière, des instants suspendus.", SortOrder = 10 },
            new ContentBlock { PageKey = "artist", SectionKey = "intro", Title = "Une histoire de regard.", Body = "À travers mon objectif, je cherche à révéler la poésie du réel : une lumière, une matière, une présence.", SortOrder = 10 },
            new ContentBlock { PageKey = "contact", SectionKey = "intro", Title = "Parlons de votre projet.", Body = "Pour une collaboration, une exposition ou simplement échanger autour de la photographie.", SortOrder = 10 },
            new ContentBlock { PageKey = "news-events", SectionKey = "intro", Title = "Nouvelles & événements", Body = "Retrouvez les actualités, les expositions et les rendez-vous autour de mon travail photographique.", SortOrder = 10 }
        };

        foreach (var item in defaults)
        {
            var exists = await db.ContentBlocks.AnyAsync(
                x => x.PageKey == item.PageKey && x.SectionKey == item.SectionKey, cancellationToken);
            if (!exists) db.ContentBlocks.Add(item);
        }

        if (!await db.Collections.AnyAsync(cancellationToken))
        {
            db.Collections.AddRange(
                new Collection { Name = "Paysages", Slug = "paysages", Description = "Paysages et horizons.", CoverImagePath = "/images/collections/paysages.webp", IsPublished = true, SortOrder = 10 },
                new Collection { Name = "Portraits", Slug = "portraits", Description = "Portraits et rencontres.", CoverImagePath = "/images/collections/portraits.webp", IsPublished = true, SortOrder = 20 },
                new Collection { Name = "Nature", Slug = "nature", Description = "Lumières et détails du vivant.", CoverImagePath = "/images/collections/nature.webp", IsPublished = true, SortOrder = 30 },
                new Collection { Name = "Regards artistiques", Slug = "regards-artistiques", Description = "Explorations et regards singuliers.", CoverImagePath = "/images/collections/regards-artistiques.webp", IsPublished = true, SortOrder = 40 });
        }

        if (!await db.NavigationItems.AnyAsync(cancellationToken))
        {
            db.NavigationItems.AddRange(
                new NavigationItem { Label = "Accueil", Url = "/", SortOrder = 10 },
                new NavigationItem { Label = "Galeries", Url = "/Gallery", SortOrder = 20 },
                new NavigationItem { Label = "L’artiste", Url = "/Artist", SortOrder = 30 },
                new NavigationItem { Label = "Contact", Url = "/Contact", SortOrder = 40 });
        }

        if (!await db.NavigationItems.AnyAsync(x => x.Url == "/Actualites", cancellationToken))
        {
            db.NavigationItems.Add(new NavigationItem
            {
                Label = "Nouvelles / Événements",
                Url = "/Actualites",
                SortOrder = 35,
                IsVisible = true
            });
        }

        var settings = new[]
        {
            new SiteSetting { Key = "site.title", Value = "Isabel Castadere", Description = "Nom affiché dans le titre du site." },
            new SiteSetting { Key = "site.tagline", Value = "Photographie · Art · Émotion", Description = "Signature du pied de page." },
            new SiteSetting { Key = "seo.description", Value = "Isabel Castadere — Photographie, art et émotion.", Description = "Description SEO du site." }
        };

        foreach (var setting in settings)
        {
            if (!await db.SiteSettings.AnyAsync(x => x.Key == setting.Key, cancellationToken))
                db.SiteSettings.Add(setting);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}