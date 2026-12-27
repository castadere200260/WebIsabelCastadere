namespace IsabelCastadere.Domain.Entities;

public sealed class NewsEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    // "news" for an article and "event" for an event announcement.
    public string Kind { get; set; } = "news";

    public string? Summary { get; set; }
    public string Body { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string? AltText { get; set; }
    public string? Location { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public DateTimeOffset? StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
    public bool IsPublished { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public int SortOrder { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<NewsEventImage> Images { get; set; } = new List<NewsEventImage>();
}