using IsabelCastadere.Domain.Entities;
using IsabelCastadere.Infrastructure.Identity;

namespace IsabelCastadere.Web.Areas.Admin.Models;

public sealed class AdminDashboardViewModel
{
    public int UnreadMessagesCount { get; init; }
    public int PublishedPhotographiesCount { get; init; }
    public int CollectionsCount { get; init; }
    public int ContentBlocksCount { get; init; }
    public int MediaAssetsCount { get; init; }
    public int NewsEventsCount { get; init; }
    public ArtistProfile Profile { get; init; } = new();
    public List<ContentBlock> ContentBlocks { get; init; } = [];
    public List<Collection> Collections { get; init; } = [];
    public Dictionary<Guid, int> PhotographyCounts { get; init; } = [];
    public Dictionary<Guid, string?> CollectionCoverPreviews { get; init; } = [];
    public Collection? SelectedCollection { get; init; }
    public List<Photography> Photographies { get; init; } = [];
    public List<ContactMessage> Messages { get; init; } = [];
    public List<NavigationItem> NavigationItems { get; init; } = [];
    public List<SiteSetting> Settings { get; init; } = [];
    public List<MediaAsset> MediaAssets { get; init; } = [];
    public List<NewsEvent> NewsEvents { get; init; } = [];
    public List<AdminUser> Users { get; init; } = [];
}