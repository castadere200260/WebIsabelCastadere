using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Web.Controllers;

[Route("Actualites")]
public sealed class NewsEventsController(PortfolioDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? type, CancellationToken cancellationToken)
    {
        var filter = (type ?? string.Empty).Trim().ToLowerInvariant();
        if (filter is not ("" or "news" or "event"))
            filter = string.Empty;

        var query = db.NewsEvents.AsNoTracking()
            .Include(x => x.Images)
            .Where(x => x.IsPublished);
        if (!string.IsNullOrEmpty(filter))
            query = query.Where(x => x.Kind == filter);

        var model = new NewsEventsPageViewModel
        {
            ActiveFilter = filter,
            Blocks = await db.ContentBlocks.AsNoTracking()
                .Where(x => x.PageKey == "news-events" && x.IsPublished)
                .ToDictionaryAsync(x => x.SectionKey, cancellationToken),
            Items = await query
                .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
                .ThenBy(x => x.SortOrder)
                .ToListAsync(cancellationToken),
            Profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(cancellationToken)
        };

        ViewData["Title"] = model.Title("intro", "Nouvelles & événements");
        return View(model);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 200)
            return NotFound();

        var item = await db.NewsEvents.AsNoTracking()
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Slug == slug && x.IsPublished, cancellationToken);

        if (item is null)
            return NotFound();

        ViewData["Title"] = item.Title;
        return View(new NewsEventDetailsViewModel
        {
            Item = item,
            Profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(cancellationToken)
        });
    }
}