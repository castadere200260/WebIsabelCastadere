using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace IsabelCastadere.Web.Controllers;

[Route("Pages")]
public sealed class PagesController(PortfolioDbContext db) : Controller
{
    [HttpGet("{pageKey}")]
    public async Task<IActionResult> Index(string pageKey, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(pageKey) || !Regex.IsMatch(pageKey, @"^[a-zA-Z0-9_-]{2,80}$"))
            return NotFound();

        var key = pageKey.ToLowerInvariant();
        var blocks = await db.ContentBlocks.AsNoTracking()
            .Where(x => x.PageKey == key && x.IsPublished)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(cancellationToken);

        if (blocks.Count == 0) return NotFound();

        ViewData["Title"] = blocks.FirstOrDefault(x => x.SectionKey == "intro")?.Title
            ?? blocks.First().Title;

        return View(new SitePageViewModel
        {
            Blocks = blocks.ToDictionary(x => x.SectionKey, StringComparer.OrdinalIgnoreCase),
            Profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(cancellationToken)
        });
    }
}