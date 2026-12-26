using IsabelCastadere.Domain.Entities;

namespace IsabelCastadere.Web.Models;

public class SitePageViewModel
{
    public Dictionary<string, ContentBlock> Blocks { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public ArtistProfile? Profile { get; init; }
    public IReadOnlyList<Collection> Collections { get; init; } = Array.Empty<Collection>();
    public IReadOnlyList<Photography> Photographies { get; init; } = Array.Empty<Photography>();

    public string Title(string key, string fallback) =>
        Blocks.TryGetValue(key, out var block) && !string.IsNullOrWhiteSpace(block.Title) ? block.Title : fallback;

    public string Body(string key, string fallback) =>
        Blocks.TryGetValue(key, out var block) && !string.IsNullOrWhiteSpace(block.Body) ? block.Body! : fallback;

    public string Image(string key, string fallback) =>
        Blocks.TryGetValue(key, out var block) && !string.IsNullOrWhiteSpace(block.ImagePath) ? block.ImagePath! : fallback;
}

public sealed class ContactPageViewModel : SitePageViewModel
{
    public ContactFormViewModel Form { get; init; } = new();
}

public sealed class ContactFormViewModel
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Votre nom est obligatoire.")]
    [System.ComponentModel.DataAnnotations.StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Votre adresse e-mail est obligatoire.")]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
    [System.ComponentModel.DataAnnotations.StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Le sujet est obligatoire.")]
    [System.ComponentModel.DataAnnotations.StringLength(180)]
    public string Subject { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Votre message est obligatoire.")]
    [System.ComponentModel.DataAnnotations.StringLength(5000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;
}