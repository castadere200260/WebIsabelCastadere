using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Web.Controllers;

public sealed class GalleryController(PortfolioDbContext db) : Controller
{
    public async Task<IActionResult> Index(Guid? collectionId, CancellationToken cancellationToken)
    {
        var model = new SitePageViewModel
        {
            Blocks = await db.ContentBlocks.AsNoTracking()
                .Where(x => x.PageKey == "gallery" && x.IsPublished)
                .ToDictionaryAsync(x => x.SectionKey, cancellationToken),
            Collections = await db.Collections.AsNoTracking().Where(x => x.IsPublished)
                .OrderBy(x => x.SortOrder).ToListAsync(cancellationToken),
            Photographies = await db.Photographies.AsNoTracking().Where(x => x.IsPublished &&
                    (!collectionId.HasValue || x.CollectionId == collectionId))
                .OrderBy(x => x.SortOrder).ThenByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken)
        };
        ViewBag.SelectedCollectionId = collectionId;
        return View(model);
    }
}