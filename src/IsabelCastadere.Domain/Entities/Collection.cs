namespace IsabelCastadere.Domain.Entities;
public sealed class Collection
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CoverImagePath { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
    public ICollection<Photography> Photographies { get; set; } = new List<Photography>();
}