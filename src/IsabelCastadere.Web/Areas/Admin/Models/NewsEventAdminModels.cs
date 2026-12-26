using IsabelCastadere.Domain.Entities;

namespace IsabelCastadere.Web.Areas.Admin.Models;

public sealed class NewsEventsAdminViewModel
{
    public IReadOnlyList<NewsEvent> Items { get; init; } = Array.Empty<NewsEvent>();
    public int PublishedCount { get; init; }
    public int DraftCount { get; init; }
}

public sealed class NewsEventEditorViewModel
{
    public NewsEvent Item { get; init; } = new() { Id = Guid.Empty };
    public IReadOnlyList<MediaAsset> MediaAssets { get; init; } = Array.Empty<MediaAsset>();
}