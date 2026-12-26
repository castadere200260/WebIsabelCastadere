namespace IsabelCastadere.Domain.Entities;

public sealed class NavigationItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = "/";
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool OpensInNewTab { get; set; }
}