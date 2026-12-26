using IsabelCastadere.Domain.Entities;

namespace IsabelCastadere.Web.Models;

public sealed class NewsEventsPageViewModel : SitePageViewModel
{
    public IReadOnlyList<NewsEvent> Items { get; init; } = Array.Empty<NewsEvent>();
    public string? ActiveFilter { get; init; }
}

public sealed class NewsEventDetailsViewModel
{
    public NewsEvent Item { get; init; } = new();
    public ArtistProfile? Profile { get; init; }
}