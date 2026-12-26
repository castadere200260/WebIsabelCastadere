using IsabelCastadere.Domain.Entities;

namespace IsabelCastadere.Web.Areas.Admin.Models;

public sealed record SitePageSectionDefinition(string Key, string Label, bool SupportsImage);

public sealed record SitePageDefinition(
    string Key,
    string Name,
    string Route,
    string Description,
    string Icon,
    IReadOnlyList<SitePageSectionDefinition> Sections);

public static class SitePageDefinitions
{
    public static IReadOnlyList<SitePageDefinition> All { get; } =
    [
        new SitePageDefinition(
            "home", "Accueil", "/",
            "Bannière principale, présentation du portfolio et mise en avant de l’artiste.",
            "⌂",
            [
                new("hero", "Bannière principale", true),
                new("hero-cta", "Bouton principal", false),
                new("portfolio", "Introduction du portfolio", true),
                new("artist", "Présentation de l’artiste", true),
                new("artist-cta", "Lien vers la page artiste", false),
                new("quote", "Citation de fin de page", true)
            ]),
        new SitePageDefinition(
            "gallery", "Galeries", "/Gallery",
            "Titre, texte d’introduction et image d’accueil des galeries.",
            "▦",
            [new("intro", "Introduction des galeries", true)]),
        new SitePageDefinition(
            "artist", "L’artiste", "/Artist",
            "Présentation de la page artiste. Le portrait principal reste également géré dans Profil artiste.",
            "I",
            [new("intro", "Introduction de la page artiste", true)]),
        new SitePageDefinition(
            "contact", "Contact", "/Contact",
            "Titre, texte d’introduction et image éventuelle de la page de contact.",
            "✉",
            [new("intro", "Introduction de la page Contact", true)]),
        new SitePageDefinition(
            "news-events", "Nouvelles / Événements", "/Actualites",
            "Introduction de la rubrique et présentation des actualités et événements publiés.",
            "✦",
            [new("intro", "Introduction des nouvelles et événements", true)])
    ];

    public static bool TryGet(string? key, out SitePageDefinition page)
    {
        page = All.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase))!;
        return page is not null;
    }

    public static string GetSectionLabel(string pageKey, string sectionKey) =>
        All.FirstOrDefault(x => x.Key == pageKey)?.Sections
            .FirstOrDefault(x => x.Key == sectionKey)?.Label ?? sectionKey;
}

public sealed class SitePageSummaryViewModel
{
    public string Key { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Route { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int SectionCount { get; init; }
    public int PublishedSectionCount { get; init; }
}

public sealed class SitePagesIndexViewModel
{
    public IReadOnlyList<SitePageSummaryViewModel> Pages { get; init; } = Array.Empty<SitePageSummaryViewModel>();
}

public sealed class SitePageEditorViewModel
{
    public SitePageDefinition Page { get; init; } = SitePageDefinitions.All[0];
    public IReadOnlyList<ContentBlock> Blocks { get; init; } = Array.Empty<ContentBlock>();
    public IReadOnlyList<MediaAsset> MediaAssets { get; init; } = Array.Empty<MediaAsset>();
}
