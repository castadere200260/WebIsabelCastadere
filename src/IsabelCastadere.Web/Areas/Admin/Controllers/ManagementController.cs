using System.Text;
using System.Text.RegularExpressions;
using IsabelCastadere.Domain.Entities;
using IsabelCastadere.Infrastructure.Identity;
using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = "CanManageSite")]
public sealed class ManagementController(
    PortfolioDbContext db,
    UserManager<AdminUser> userManager,
    IWebHostEnvironment environment) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Tableau de bord";
        ViewData["AdminPage"] = "Index";

        var model = new AdminDashboardViewModel
        {
            UnreadMessagesCount = await db.ContactMessages.CountAsync(x => !x.IsRead, cancellationToken),
            PublishedPhotographiesCount = await db.Photographies.CountAsync(x => x.IsPublished, cancellationToken),
            CollectionsCount = await db.Collections.CountAsync(cancellationToken),
            ContentBlocksCount = await db.ContentBlocks.CountAsync(cancellationToken),
            MediaAssetsCount = await db.MediaAssets.CountAsync(cancellationToken),
            NewsEventsCount = await db.NewsEvents.CountAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Content() => RedirectToAction(nameof(Pages));

    [HttpGet]
    public async Task<IActionResult> Pages(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Pages du site";
        ViewData["AdminPage"] = "Pages";

        var blocks = await db.ContentBlocks.AsNoTracking().ToListAsync(cancellationToken);
        var pages = SitePageDefinitions.All.Select(page =>
        {
            var pageBlocks = blocks.Where(x => x.PageKey == page.Key).ToList();
            return new SitePageSummaryViewModel
            {
                Key = page.Key,
                Name = page.Name,
                Route = page.Route,
                Description = page.Description,
                SectionCount = pageBlocks.Count,
                PublishedSectionCount = pageBlocks.Count(x => x.IsPublished)
            };
        }).ToList();

        return View(new SitePagesIndexViewModel { Pages = pages });
    }

    [HttpGet]
    public async Task<IActionResult> EditPage(string pageKey, CancellationToken cancellationToken)
    {
        if (!SitePageDefinitions.TryGet(pageKey, out var page))
            return NotFound();

        ViewData["Title"] = page.Name;
        ViewData["AdminPage"] = "Pages";

        var blocks = await db.ContentBlocks.AsNoTracking()
            .Where(x => x.PageKey == page.Key)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.SectionKey)
            .ToListAsync(cancellationToken);

        var media = await db.MediaAssets.AsNoTracking()
            .OrderByDescending(x => x.UploadedAt)
            .ToListAsync(cancellationToken);

        return View(new SitePageEditorViewModel
        {
            Page = page,
            Blocks = blocks,
            MediaAssets = media
        });
    }

    [HttpGet]
    public async Task<IActionResult> NewsEvents(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Nouvelles / Événements";
        ViewData["AdminPage"] = "NewsEvents";

        var items = await db.NewsEvents.AsNoTracking()
            .Include(x => x.Images)
            .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
            .ThenBy(x => x.SortOrder)
            .ToListAsync(cancellationToken);

        return View(new NewsEventsAdminViewModel
        {
            Items = items,
            PublishedCount = items.Count(x => x.IsPublished),
            DraftCount = items.Count(x => !x.IsPublished)
        });
    }

    [HttpGet]
    public async Task<IActionResult> EditNewsEvent(Guid? id, CancellationToken cancellationToken)
    {
        ViewData["Title"] = id.HasValue ? "Modifier une publication" : "Nouvelle publication";
        ViewData["AdminPage"] = "NewsEvents";

        NewsEvent item;
        if (id.HasValue)
        {
            var existing = await db.NewsEvents.AsNoTracking()
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken);
            if (existing is null) return NotFound();
            item = existing;
        }
        else
        {
            item = new NewsEvent { Id = Guid.Empty, Kind = "news", IsPublished = false };
        }

        return View(new NewsEventEditorViewModel
        {
            Item = item,
            MediaAssets = await db.MediaAssets.AsNoTracking()
                .OrderByDescending(x => x.UploadedAt)
                .ToListAsync(cancellationToken)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Collections(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Collections";
        ViewData["AdminPage"] = "Collections";

        var collections = await db.Collections.AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ToListAsync(cancellationToken);
        var photographs = await db.Photographies.AsNoTracking()
            .Where(x => x.CollectionId.HasValue)
            .OrderBy(x => x.SortOrder)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        var coverPreviews = collections.ToDictionary(
            collection => collection.Id,
            collection =>
                photographs.FirstOrDefault(photo =>
                    photo.CollectionId == collection.Id &&
                    photo.ImagePath == collection.CoverImagePath)?.ImagePath
                ?? photographs.FirstOrDefault(photo => photo.CollectionId == collection.Id)?.ImagePath);

        return View(new AdminDashboardViewModel
        {
            Collections = collections,
            PhotographyCounts = photographs
                .GroupBy(photo => photo.CollectionId!.Value)
                .ToDictionary(group => group.Key, group => group.Count()),
            CollectionCoverPreviews = coverPreviews
        });
    }

    [HttpGet]
    public IActionResult Photographies()
    {
        return RedirectToAction(nameof(Collections));
    }

    [HttpGet]
    public async Task<IActionResult> CollectionDetail(Guid id, CancellationToken cancellationToken)
    {
        var collection = await db.Collections.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (collection is null)
            return NotFound();

        ViewData["Title"] = collection.Name;
        ViewData["AdminPage"] = "Collections";

        return View(new AdminDashboardViewModel
        {
            SelectedCollection = collection,
            Photographies = await db.Photographies.AsNoTracking()
                .Where(x => x.CollectionId == id)
                .OrderBy(x => x.SortOrder)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Media(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Bibliothèque d’images";
        ViewData["AdminPage"] = "Media";
        return View(await LoadPageModelAsync("media", cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Profil artiste";
        ViewData["AdminPage"] = "Profile";
        return View(await LoadPageModelAsync("profile", cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Messages(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Messages de contact";
        ViewData["AdminPage"] = "Messages";
        return View(await LoadPageModelAsync("messages", cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Navigation(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Menus du site";
        ViewData["AdminPage"] = "Navigation";
        return View(await LoadPageModelAsync("navigation", cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Paramètres";
        ViewData["AdminPage"] = "Settings";
        return View(await LoadPageModelAsync("settings", cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Users(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Utilisateurs & rôles";
        ViewData["AdminPage"] = "Users";
        return View(await LoadPageModelAsync("users", cancellationToken));
    }

    private async Task<AdminDashboardViewModel> LoadPageModelAsync(string page, CancellationToken cancellationToken)
    {
        return page switch
        {
            "collections" => new AdminDashboardViewModel
            {
                Collections = await db.Collections.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(cancellationToken),
                PhotographyCounts = await db.Photographies.AsNoTracking()
                    .Where(x => x.CollectionId.HasValue)
                    .GroupBy(x => x.CollectionId!.Value)
                    .Select(group => new { CollectionId = group.Key, Count = group.Count() })
                    .ToDictionaryAsync(x => x.CollectionId, x => x.Count, cancellationToken)
            },
            "photographies" => new AdminDashboardViewModel
            {
                Collections = await db.Collections.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)
            },
            "media" => new AdminDashboardViewModel
            {
                MediaAssets = await db.MediaAssets.OrderByDescending(x => x.UploadedAt).Take(200).ToListAsync(cancellationToken)
            },
            "profile" => new AdminDashboardViewModel
            {
                Profile = await db.ArtistProfiles.FirstOrDefaultAsync(cancellationToken) ?? new ArtistProfile(),
                MediaAssets = await db.MediaAssets.AsNoTracking()
                    .OrderByDescending(x => x.UploadedAt)
                    .Take(200)
                    .ToListAsync(cancellationToken)
            },
            "messages" => new AdminDashboardViewModel
            {
                Messages = await db.ContactMessages.OrderByDescending(x => x.ReceivedAt).Take(200).ToListAsync(cancellationToken)
            },
            "navigation" => new AdminDashboardViewModel
            {
                NavigationItems = await db.NavigationItems.OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)
            },
            "settings" => new AdminDashboardViewModel
            {
                Settings = await db.SiteSettings.OrderBy(x => x.Key).ToListAsync(cancellationToken)
            },
            "users" => new AdminDashboardViewModel
            {
                Users = await userManager.Users.OrderBy(x => x.Email).ToListAsync(cancellationToken)
            },
            _ => new AdminDashboardViewModel()
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveNewsEvent(
        Guid? id,
        string title,
        string kind,
        string? summary,
        string body,
        List<Guid>? mediaAssetIds,
        bool removeImages,
        string? location,
        string? websiteUrl,
        string? facebookUrl,
        string? instagramUrl,
        DateTimeOffset? startsAt,
        DateTimeOffset? endsAt,
        bool isPublished,
        int sortOrder,
        CancellationToken cancellationToken)
    {
        kind = (kind ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(title) || title.Length > 180 ||
            (summary?.Length ?? 0) > 600 || string.IsNullOrWhiteSpace(body) || body.Length > 50000 ||
            location?.Length > 180 || kind is not ("news" or "event"))
        {
            TempData["ErrorMessage"] = "Vérifiez le titre, le type, le résumé et le contenu de la publication.";
            return RedirectToAction(nameof(NewsEvents));
        }

        if (!TryNormalizeExternalUrl(websiteUrl, out var normalizedWebsiteUrl) ||
            !TryNormalizeExternalUrl(facebookUrl, out var normalizedFacebookUrl) ||
            !TryNormalizeExternalUrl(instagramUrl, out var normalizedInstagramUrl))
        {
            TempData["ErrorMessage"] = "Les liens doivent être des adresses web complètes commençant par http:// ou https://.";
            return RedirectToAction(nameof(EditNewsEvent), new { id });
        }

        if (startsAt.HasValue && endsAt.HasValue && endsAt.Value < startsAt.Value)
        {
            TempData["ErrorMessage"] = "La date de fin doit être postérieure à la date de début.";
            return RedirectToAction(nameof(NewsEvents));
        }

        NewsEvent item;
        if (id.HasValue && id.Value != Guid.Empty)
        {
            item = await db.NewsEvents
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
                ?? throw new InvalidOperationException("La publication à modifier est introuvable.");
        }
        else
        {
            item = new NewsEvent { Id = Guid.NewGuid(), CreatedAt = DateTimeOffset.UtcNow };
            db.NewsEvents.Add(item);
        }

        var selectedMediaIds = (mediaAssetIds ?? [])
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToList();

        if (selectedMediaIds.Count > 20)
        {
            TempData["ErrorMessage"] = "Vous pouvez associer au maximum 20 images à une publication.";
            return RedirectToAction(nameof(EditNewsEvent), new { id });
        }

        if (removeImages)
        {
            item.Images.Clear();
            item.ImagePath = null;
            item.AltText = null;
        }
        else if (selectedMediaIds.Count > 0)
        {
            var selectedMedia = await db.MediaAssets.AsNoTracking()
                .Where(x => selectedMediaIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (selectedMedia.Count != selectedMediaIds.Count)
            {
                TempData["ErrorMessage"] = "Une ou plusieurs images sélectionnées ne sont plus disponibles dans la médiathèque.";
                return RedirectToAction(nameof(EditNewsEvent), new { id });
            }

            var mediaById = selectedMedia.ToDictionary(x => x.Id);
            item.Images.Clear();

            for (var index = 0; index < selectedMediaIds.Count; index++)
            {
                var media = mediaById[selectedMediaIds[index]];
                item.Images.Add(new NewsEventImage
                {
                    NewsEventId = item.Id,
                    ImagePath = media.RelativePath,
                    AltText = media.AltText,
                    SortOrder = index
                });
            }

            var primaryImage = item.Images.OrderBy(x => x.SortOrder).First();
            item.ImagePath = primaryImage.ImagePath;
            item.AltText = primaryImage.AltText;
        }
        else if (item.Images.Count > 0)
        {
            var primaryImage = item.Images.OrderBy(x => x.SortOrder).First();
            item.ImagePath = primaryImage.ImagePath;
            item.AltText = primaryImage.AltText;
        }

        item.Title = title.Trim();
        item.Slug = await UniqueNewsEventSlugAsync(Slugify(title), item.Id, cancellationToken);
        item.Kind = kind;
        item.Summary = summary?.Trim();
        item.Body = body.Trim();
        item.Location = location?.Trim();
        item.WebsiteUrl = normalizedWebsiteUrl;
        item.FacebookUrl = normalizedFacebookUrl;
        item.InstagramUrl = normalizedInstagramUrl;
        item.StartsAt = startsAt?.ToUniversalTime();
        item.EndsAt = endsAt?.ToUniversalTime();
        item.SortOrder = sortOrder;
        item.IsPublished = isPublished;
        item.PublishedAt = isPublished ? item.PublishedAt ?? DateTimeOffset.UtcNow : null;
        item.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        TempData["StatusMessage"] = isPublished
            ? "La publication est enregistrée et visible sur le site."
            : "Le brouillon est enregistré. Il n’est pas visible sur le site.";
        return RedirectToAction(nameof(NewsEvents));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNewsEvent(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.NewsEvents.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (item is null)
            return Success("Publication introuvable ou déjà supprimée.", "news-events");

        db.NewsEvents.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return Success("Publication supprimée. Le fichier image reste disponible dans la médiathèque.", "news-events");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePageBlock(
        Guid id,
        string pageKey,
        string title,
        string? body,
        Guid? mediaAssetId,
        bool removeImage,
        bool isPublished,
        int sortOrder,
        CancellationToken cancellationToken)
    {
        if (!SitePageDefinitions.TryGet(pageKey, out var page))
            return NotFound();

        var block = await db.ContentBlocks.FirstOrDefaultAsync(
            x => x.Id == id && x.PageKey == page.Key, cancellationToken);

        if (block is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(title) || title.Length > 240 || (body?.Length ?? 0) > 20000)
        {
            TempData["ErrorMessage"] = "Le titre est obligatoire (240 caractères maximum) et le texte est limité à 20 000 caractères.";
            return RedirectToAction(nameof(EditPage), new { pageKey = page.Key });
        }

        if (removeImage)
        {
            block.ImagePath = null;
        }
        else if (mediaAssetId.HasValue)
        {
            var media = await db.MediaAssets.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == mediaAssetId.Value, cancellationToken);

            if (media is null)
            {
                TempData["ErrorMessage"] = "L’image sélectionnée n’existe plus dans la médiathèque. Choisissez une autre image.";
                return RedirectToAction(nameof(EditPage), new { pageKey = page.Key });
            }

            block.ImagePath = media.RelativePath;
        }

        block.Title = title.Trim();
        block.Body = body?.Trim();
        block.IsPublished = isPublished;
        block.SortOrder = sortOrder;
        block.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "La section « " + SitePageDefinitions.GetSectionLabel(page.Key, block.SectionKey) + " » a été enregistrée.";
        return RedirectToAction(nameof(EditPage), new { pageKey = page.Key });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProfile(string displayName, string? tagline, string? biography,
        string? portraitPath, string? contactEmail, string? contactPhone, string? location,
        string? instagramUrl, string? facebookUrl, string? websiteUrl, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(displayName) || displayName.Length > 160)
            return Fail("Le nom de l’artiste est obligatoire (160 caractères maximum).", "profile");
        if (!IsSafeLocalPath(portraitPath))
            return Fail("Le portrait doit utiliser un chemin local du site.", "profile");

        var profile = await db.ArtistProfiles.FirstOrDefaultAsync(cancellationToken);
        if (profile is null) { profile = new ArtistProfile(); db.ArtistProfiles.Add(profile); }
        profile.DisplayName = displayName.Trim();
        profile.Tagline = tagline?.Trim();
        profile.Biography = biography?.Trim();
        profile.PortraitPath = string.IsNullOrWhiteSpace(portraitPath) ? null : portraitPath.Trim();
        profile.ContactEmail = contactEmail?.Trim();
        profile.ContactPhone = contactPhone?.Trim();
        profile.Location = location?.Trim();
        profile.InstagramUrl = instagramUrl?.Trim();
        profile.FacebookUrl = facebookUrl?.Trim();
        profile.WebsiteUrl = websiteUrl?.Trim();
        profile.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Success("Profil artiste enregistré.", "profile");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCollection(Guid? id, string name, string? description,
        bool isPublished, int sortOrder, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 160 || (description?.Length ?? 0) > 2000)
            return Fail("Le nom de la collection est obligatoire et sa description est limitée à 2 000 caractères.", "collections");

        var item = id.HasValue
            ? await db.Collections.FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
            : new Collection();
        if (item is null) return Fail("Collection introuvable.", "collections");
        item.Name = name.Trim();
        item.Slug = await UniqueSlugAsync(Slugify(name), item.Id, cancellationToken);
        item.Description = description?.Trim();
        item.IsPublished = isPublished;
        item.SortOrder = sortOrder;
        if (!id.HasValue) db.Collections.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        TempData["StatusMessage"] = "Collection enregistrée. Vous pouvez maintenant choisir sa couverture parmi ses photographies.";
        return RedirectToAction(nameof(CollectionDetail), new { id = item.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCollectionCover(
        Guid id,
        Guid coverPhotographyId,
        CancellationToken cancellationToken)
    {
        var collection = await db.Collections.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (collection is null)
            return NotFound();

        if (coverPhotographyId == Guid.Empty)
        {
            collection.CoverImagePath = null;
        }
        else
        {
            var photograph = await db.Photographies.FirstOrDefaultAsync(
                x => x.Id == coverPhotographyId && x.CollectionId == id,
                cancellationToken);

            if (photograph is null)
            {
                TempData["ErrorMessage"] = "La photo sélectionnée n’appartient pas à cette collection.";
                return RedirectToAction(nameof(CollectionDetail), new { id });
            }

            collection.CoverImagePath = photograph.ImagePath;
        }

        await db.SaveChangesAsync(cancellationToken);
        TempData["StatusMessage"] = collection.CoverImagePath is null
            ? "La couverture de la collection a été retirée."
            : "La nouvelle couverture de la collection est enregistrée.";
        return RedirectToAction(nameof(CollectionDetail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCollection(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.Collections.FindAsync([id], cancellationToken);
        if (item is null)
            return Success("Collection introuvable ou déjà supprimée.", "collections");

        var photoCount = await db.Photographies.CountAsync(x => x.CollectionId == id, cancellationToken);
        if (photoCount > 0)
            return Fail($"Cette collection contient {photoCount} photographie(s). Supprimez ou déplacez d’abord ses photographies.", "collections");

        db.Collections.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return Success("Collection supprimée.", "collections");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(320L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 320L * 1024 * 1024)]
    public async Task<IActionResult> UploadCollectionPhotographies(
        Guid id,
        List<IFormFile> files,
        bool publish,
        CancellationToken cancellationToken)
    {
        var collection = await db.Collections.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (collection is null)
            return NotFound();

        if (files is null || files.Count == 0)
            return Fail("Sélectionnez au moins une photographie.", "collections");

        if (files.Count > 20)
            return Fail("Vous pouvez téléverser au maximum 20 photographies à la fois.", "collections");

        var webRoot = environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(environment.ContentRootPath, "wwwroot");

        var uploadDirectory = Path.Combine(webRoot, "uploads", "collections", collection.Id.ToString("N"));
        Directory.CreateDirectory(uploadDirectory);

        var existingSlugs = await db.Photographies
            .Select(x => x.Slug)
            .ToListAsync(cancellationToken);
        var usedSlugs = new HashSet<string>(existingSlugs, StringComparer.OrdinalIgnoreCase);
        var nextSortOrder = (await db.Photographies
            .Where(x => x.CollectionId == id)
            .Select(x => (int?)x.SortOrder)
            .MaxAsync(cancellationToken) ?? 0) + 10;

        var uploadedPaths = new List<string>();
        var ignoredFiles = new List<string>();
        var addedCount = 0;

        foreach (var file in files)
        {
            if (file is null || file.Length == 0)
            {
                ignoredFiles.Add("un fichier vide");
                continue;
            }

            if (file.Length > 15L * 1024 * 1024)
            {
                ignoredFiles.Add(Path.GetFileName(file.FileName) + " (plus de 15 Mo)");
                continue;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => null
            };

            if (contentType is null || !await HasValidImageSignatureAsync(file, extension, cancellationToken))
            {
                ignoredFiles.Add(Path.GetFileName(file.FileName) + " (format d’image non valide)");
                continue;
            }

            var title = BuildPhotoTitle(file.FileName);
            if (string.IsNullOrWhiteSpace(title))
                title = "Photographie " + (addedCount + 1);

            var baseSlug = Slugify(title);
            if (string.IsNullOrWhiteSpace(baseSlug))
                baseSlug = Guid.NewGuid().ToString("N");

            var slug = baseSlug;
            var suffix = 2;
            while (!usedSlugs.Add(slug))
                slug = baseSlug + "-" + suffix++;

            var fileName = Guid.NewGuid().ToString("N") + extension;
            var destination = Path.Combine(uploadDirectory, fileName);
            var relativePath = "/uploads/collections/" + collection.Id.ToString("N") + "/" + fileName;

            await using (var stream = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                await file.CopyToAsync(stream, cancellationToken);

            uploadedPaths.Add(destination);

            db.Photographies.Add(new Photography
            {
                Title = title,
                Slug = slug,
                ImagePath = relativePath,
                AltText = title,
                CollectionId = collection.Id,
                IsPublished = publish,
                SortOrder = nextSortOrder,
                CreatedAt = DateTimeOffset.UtcNow
            });

            db.MediaAssets.Add(new MediaAsset
            {
                FileName = Path.GetFileName(file.FileName),
                RelativePath = relativePath,
                ContentType = contentType,
                SizeBytes = file.Length,
                AltText = title
            });

            if (string.IsNullOrWhiteSpace(collection.CoverImagePath))
                collection.CoverImagePath = relativePath;

            nextSortOrder += 10;
            addedCount++;
        }

        if (addedCount == 0)
        {
            foreach (var path in uploadedPaths)
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

            var detailError = ignoredFiles.Count == 0
                ? "Aucune photographie valide n’a été téléversée."
                : "Aucune photographie n’a été ajoutée : " + string.Join(", ", ignoredFiles);
            TempData["ErrorMessage"] = detailError;
            return RedirectToAction(nameof(CollectionDetail), new { id });
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            foreach (var path in uploadedPaths)
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            throw;
        }

        TempData["StatusMessage"] = addedCount + " photographie(s) ajoutée(s) à la collection « " + collection.Name + " ».";
        if (ignoredFiles.Count > 0)
            TempData["ErrorMessage"] = "Fichiers ignorés : " + string.Join(", ", ignoredFiles);

        return RedirectToAction(nameof(CollectionDetail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePhotography(Guid? id, string title, string? description,
        string imagePath, string? altText, Guid? collectionId, bool isPublished, int sortOrder,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 180 ||
            (description?.Length ?? 0) > 2000 || (altText?.Length ?? 0) > 300 || !IsSafeLocalPath(imagePath) ||
            string.IsNullOrWhiteSpace(imagePath))
            return Fail("Le titre et un chemin d’image local valide sont obligatoires.", "photographies");
        if (collectionId.HasValue && !await db.Collections.AnyAsync(x => x.Id == collectionId.Value, cancellationToken))
            return Fail("La collection sélectionnée n’existe pas.", "photographies");

        var item = id.HasValue
            ? await db.Photographies.FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
            : new Photography();
        if (item is null) return Fail("Photographie introuvable.", "photographies");
        item.Title = title.Trim();
        item.Slug = await UniquePhotoSlugAsync(Slugify(title), item.Id, cancellationToken);
        item.Description = description?.Trim();
        item.ImagePath = imagePath.Trim();
        item.AltText = altText?.Trim();
        item.CollectionId = collectionId;
        item.IsPublished = isPublished;
        item.SortOrder = sortOrder;
        if (!id.HasValue) db.Photographies.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "Photographie mise à jour.";
        if (collectionId.HasValue)
            return RedirectToAction(nameof(CollectionDetail), new { id = collectionId.Value });

        return RedirectToAction(nameof(Collections));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePhotography(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.Photographies.FindAsync([id], cancellationToken);
        if (item is null)
            return Success("Photographie introuvable ou déjà supprimée.", "collections");

        var collectionId = item.CollectionId;
        var imagePath = item.ImagePath;
        var media = await db.MediaAssets.FirstOrDefaultAsync(x => x.RelativePath == imagePath, cancellationToken);

        if (collectionId.HasValue)
        {
            var collection = await db.Collections.FirstOrDefaultAsync(x => x.Id == collectionId.Value, cancellationToken);
            if (collection is not null && string.Equals(collection.CoverImagePath, imagePath, StringComparison.Ordinal))
            {
                collection.CoverImagePath = await db.Photographies
                    .Where(x => x.CollectionId == collectionId.Value && x.Id != id)
                    .OrderBy(x => x.SortOrder)
                    .ThenByDescending(x => x.CreatedAt)
                    .Select(x => x.ImagePath)
                    .FirstOrDefaultAsync(cancellationToken);
            }
        }

        db.Photographies.Remove(item);
        await db.SaveChangesAsync(cancellationToken);

        var imageStillUsed =
            await db.Photographies.AnyAsync(x => x.ImagePath == imagePath, cancellationToken) ||
            await db.ContentBlocks.AnyAsync(x => x.ImagePath == imagePath, cancellationToken) ||
            await db.Collections.AnyAsync(x => x.CoverImagePath == imagePath, cancellationToken) ||
            await db.ArtistProfiles.AnyAsync(x => x.PortraitPath == imagePath, cancellationToken);

        if (!imageStillUsed)
        {
            DeleteUploadedFileIfSafe(imagePath);
            if (media is not null)
            {
                db.MediaAssets.Remove(media);
                await db.SaveChangesAsync(cancellationToken);
            }
        }

        TempData["StatusMessage"] = "Photographie supprimée. La couverture de la collection a été mise à jour si nécessaire.";
        return collectionId.HasValue
            ? RedirectToAction(nameof(CollectionDetail), new { id = collectionId.Value })
            : RedirectToAction(nameof(Collections));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMessageRead(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.ContactMessages.FindAsync([id], cancellationToken);
        if (item is not null) { item.IsRead = !item.IsRead; await db.SaveChangesAsync(cancellationToken); }
        return Success("État du message mis à jour.", "messages");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessage(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.ContactMessages.FindAsync([id], cancellationToken);
        if (item is not null) { db.ContactMessages.Remove(item); await db.SaveChangesAsync(cancellationToken); }
        return Success("Message supprimé.", "messages");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveNavigation(Guid? id, string label, string url, int sortOrder,
        bool isVisible, bool opensInNewTab, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(label) || label.Length > 100 || !IsSafeNavigationUrl(url))
            return Fail("Le libellé et une URL locale ou HTTPS valide sont obligatoires.", "navigation");
        var item = id.HasValue
            ? await db.NavigationItems.FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
            : new NavigationItem();
        if (item is null) return Fail("Élément de navigation introuvable.", "navigation");
        item.Label = label.Trim();
        item.Url = url.Trim();
        item.SortOrder = sortOrder;
        item.IsVisible = isVisible;
        item.OpensInNewTab = opensInNewTab;
        if (!id.HasValue) db.NavigationItems.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return Success("Menu enregistré.", "navigation");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNavigation(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.NavigationItems.FindAsync([id], cancellationToken);
        if (item is not null) { db.NavigationItems.Remove(item); await db.SaveChangesAsync(cancellationToken); }
        return Success("Élément de menu supprimé.", "navigation");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSetting(Guid? id, string key, string value, string? description,
        CancellationToken cancellationToken)
    {
        key = CleanKey(key);
        if (key.Length is < 2 or > 120 || string.IsNullOrWhiteSpace(value))
            return Fail("La clé et la valeur du paramètre sont obligatoires.", "settings");
        var item = id.HasValue
            ? await db.SiteSettings.FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken)
            : await db.SiteSettings.FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
        if (item is null) { item = new SiteSetting(); db.SiteSettings.Add(item); }
        if (await db.SiteSettings.AnyAsync(x => x.Key == key && x.Id != item.Id, cancellationToken))
            return Fail("Cette clé de paramètre existe déjà.", "settings");
        item.Key = key;
        item.Value = value.Trim();
        item.Description = description?.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return Success("Paramètre enregistré.", "settings");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSetting(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.SiteSettings.FindAsync([id], cancellationToken);
        if (item is not null) { db.SiteSettings.Remove(item); await db.SaveChangesAsync(cancellationToken); }
        return Success("Paramètre supprimé.", "settings");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(15 * 1024 * 1024)]
    public async Task<IActionResult> UploadMedia(IFormFile file, string? altText, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0) return Fail("Sélectionnez une image.", "media");
        if (file.Length > 15 * 1024 * 1024) return Fail("L’image dépasse la limite de 15 Mo.", "media");
        if ((altText?.Length ?? 0) > 300) return Fail("Le texte alternatif ne peut pas dépasser 300 caractères.", "media");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg", [".jpeg"] = "image/jpeg",
            [".png"] = "image/png", [".webp"] = "image/webp"
        };
        if (!allowed.TryGetValue(extension, out var contentType))
            return Fail("Formats acceptés : JPG, PNG et WebP.", "media");
        if (!string.Equals(file.ContentType, contentType, StringComparison.OrdinalIgnoreCase))
            return Fail("Le type de fichier envoyé ne correspond pas à son extension.", "media");

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var uploadDirectory = Path.Combine(environment.WebRootPath ?? "wwwroot", "uploads");
        Directory.CreateDirectory(uploadDirectory);
        var destination = Path.Combine(uploadDirectory, fileName);
        await using (var stream = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            await file.CopyToAsync(stream, cancellationToken);

        db.MediaAssets.Add(new MediaAsset
        {
            FileName = Path.GetFileName(file.FileName),
            RelativePath = $"/uploads/{fileName}",
            ContentType = contentType,
            SizeBytes = file.Length,
            AltText = altText?.Trim()
        });
        await db.SaveChangesAsync(cancellationToken);
        return Success("Image téléversée. Copiez son chemin dans le champ image souhaité.", "media");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMedia(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.MediaAssets.FindAsync([id], cancellationToken);
        if (item is null) return Success("Image introuvable ou déjà supprimée.", "media");

        var usedByContent = await db.ContentBlocks.AnyAsync(x => x.ImagePath == item.RelativePath, cancellationToken);
        var usedByCollection = await db.Collections.AnyAsync(x => x.CoverImagePath == item.RelativePath, cancellationToken);
        var usedByPhoto = await db.Photographies.AnyAsync(x => x.ImagePath == item.RelativePath, cancellationToken);
        var usedByProfile = await db.ArtistProfiles.AnyAsync(x => x.PortraitPath == item.RelativePath, cancellationToken);
        var usedByNewsEvent = await db.NewsEvents.AnyAsync(x => x.ImagePath == item.RelativePath, cancellationToken);
        var usedByNewsEventGallery = await db.NewsEventImages.AnyAsync(x => x.ImagePath == item.RelativePath, cancellationToken);
        if (usedByContent || usedByCollection || usedByPhoto || usedByProfile || usedByNewsEvent || usedByNewsEventGallery)
            return Fail("Cette image est encore utilisée par une page, une photographie, une collection, le profil artiste ou une publication. Remplacez d’abord ses références.", "media");

        if (item.RelativePath.StartsWith("/uploads/", StringComparison.Ordinal))
        {
            var root = Path.GetFullPath(environment.WebRootPath ?? "wwwroot");
            var path = Path.GetFullPath(Path.Combine(root, item.RelativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
            if (path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
        db.MediaAssets.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return Success("Image supprimée de la bibliothèque.", "media");
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(string email, string displayName, string password, string role,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(displayName) ||
            string.IsNullOrWhiteSpace(password) || role is not ("Admin" or "Editor"))
            return Fail("E-mail, nom, mot de passe et rôle sont obligatoires.", "users");

        var user = new AdminUser { UserName = email.Trim(), Email = email.Trim(), DisplayName = displayName.Trim(), IsActive = true, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return Fail(string.Join(" ", result.Errors.Select(x => x.Description)), "users");

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return Fail(string.Join(" ", roleResult.Errors.Select(x => x.Description)), "users");
        }
        return Success("Utilisateur créé.", "users");
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetUserActive(string id, bool isActive, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return Fail("Utilisateur introuvable.", "users");
        if (!isActive && user.Id == userManager.GetUserId(User))
            return Fail("Vous ne pouvez pas désactiver votre propre compte.", "users");

        if (!isActive && await userManager.IsInRoleAsync(user, "Admin"))
        {
            var activeAdmins = await userManager.GetUsersInRoleAsync("Admin");
            if (activeAdmins.Count(x => x.IsActive) <= 1)
                return Fail("Le dernier administrateur actif ne peut pas être désactivé.", "users");
        }

        user.IsActive = isActive;
        await userManager.UpdateAsync(user);
        return Success("Compte utilisateur mis à jour.", "users");
    }


    private static string GetPageAction(string section) => section switch
    {
        "content" => nameof(Pages),
        "news-events" => nameof(NewsEvents),
        "collections" => nameof(Collections),
        "photographies" => nameof(Photographies),
        "media" => nameof(Media),
        "profile" => nameof(Profile),
        "messages" => nameof(Messages),
        "navigation" => nameof(Navigation),
        "settings" => nameof(Settings),
        "users" => nameof(Users),
        _ => nameof(Index)
    };

    private IActionResult Fail(string message, string section)
    {
        TempData["ErrorMessage"] = message;
        return RedirectToAction(GetPageAction(section));
    }

    private IActionResult Success(string message, string section)
    {
        TempData["StatusMessage"] = message;
        return RedirectToAction(GetPageAction(section));
    }

    private static bool TryNormalizeExternalUrl(string? value, out string? normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(value))
            return true;

        var candidate = value.Trim();
        if (candidate.Length > 500 ||
            !Uri.TryCreate(candidate, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrWhiteSpace(uri.Host))
        {
            return false;
        }

        normalized = uri.AbsoluteUri;
        return true;
    }

    private static bool IsSafeLocalPath(string? value) =>
        string.IsNullOrWhiteSpace(value) ||
        (value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal) && !value.Contains("..", StringComparison.Ordinal));

    private static bool IsSafeNavigationUrl(string? value) =>
        !string.IsNullOrWhiteSpace(value) &&
        (value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal) ||
         value.StartsWith("https://", StringComparison.OrdinalIgnoreCase));

    private static string CleanKey(string? value) =>
        Regex.Replace((value ?? string.Empty).Trim().ToLowerInvariant(), @"[^a-z0-9_-]+", "-").Trim('-');


    private static string BuildPhotoTitle(string fileName)
    {
        var title = Path.GetFileNameWithoutExtension(Path.GetFileName(fileName));
        title = title.Replace('_', ' ').Replace('-', ' ');
        return Regex.Replace(title, @"\s+", " ").Trim();
    }

    private static async Task<bool> HasValidImageSignatureAsync(
        IFormFile file,
        string extension,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var header = new byte[12];
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);

        return extension switch
        {
            ".jpg" or ".jpeg" =>
                read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" =>
                read >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" =>
                read >= 12 &&
                header.AsSpan(0, 4).SequenceEqual(System.Text.Encoding.ASCII.GetBytes("RIFF")) &&
                header.AsSpan(8, 4).SequenceEqual(System.Text.Encoding.ASCII.GetBytes("WEBP")),
            _ => false
        };
    }

    private void DeleteUploadedFileIfSafe(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/", StringComparison.Ordinal))
            return;

        var webRoot = environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(environment.ContentRootPath, "wwwroot");

        var root = Path.GetFullPath(webRoot);
        var path = Path.GetFullPath(Path.Combine(
            root,
            relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        if (path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
            System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
    }

    private static string Slugify(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        foreach (var character in normalized)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character) == System.Globalization.UnicodeCategory.NonSpacingMark)
                continue;
            if (char.IsLetterOrDigit(character)) builder.Append(char.ToLowerInvariant(character));
            else if (builder.Length > 0 && builder[^1] != '-') builder.Append('-');
        }
        return builder.ToString().Trim('-');
    }

    private async Task<string> UniqueSlugAsync(string baseSlug, Guid currentId, CancellationToken cancellationToken)
    {
        var slug = string.IsNullOrWhiteSpace(baseSlug) ? Guid.NewGuid().ToString("N") : baseSlug;
        var candidate = slug;
        var suffix = 2;
        while (await db.Collections.AnyAsync(x => x.Slug == candidate && x.Id != currentId, cancellationToken))
            candidate = $"{slug}-{suffix++}";
        return candidate;
    }

    private async Task<string> UniqueNewsEventSlugAsync(string baseSlug, Guid currentId, CancellationToken cancellationToken)
    {
        var slug = string.IsNullOrWhiteSpace(baseSlug) ? Guid.NewGuid().ToString("N") : baseSlug;
        var candidate = slug;
        var suffix = 2;
        while (await db.NewsEvents.AnyAsync(x => x.Slug == candidate && x.Id != currentId, cancellationToken))
            candidate = $"{slug}-{suffix++}";
        return candidate;
    }

    private async Task<string> UniquePhotoSlugAsync(string baseSlug, Guid currentId, CancellationToken cancellationToken)
    {
        var slug = string.IsNullOrWhiteSpace(baseSlug) ? Guid.NewGuid().ToString("N") : baseSlug;
        var candidate = slug;
        var suffix = 2;
        while (await db.Photographies.AnyAsync(x => x.Slug == candidate && x.Id != currentId, cancellationToken))
            candidate = $"{slug}-{suffix++}";
        return candidate;
    }
}