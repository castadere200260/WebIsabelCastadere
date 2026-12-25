namespace IsabelCastadere.Domain.Entities;
public sealed class Photography
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public string? Description { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
    public Guid? CollectionId { get; set; }
    public Collection? Collection { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}