namespace IsabelCastadere.Domain.Entities;

public sealed class NewsEventImage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid NewsEventId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
    public NewsEvent NewsEvent { get; set; } = null!;
}
