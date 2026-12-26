using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Web.Controllers;

public sealed class ArtistController(PortfolioDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new SitePageViewModel
        {
            Blocks = await db.ContentBlocks.AsNoTracking()
                .Where(x => x.PageKey == "artist" && x.IsPublished)
                .ToDictionaryAsync(x => x.SectionKey, cancellationToken),
            Profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(cancellationToken)
        };
        return View(model);
    }
}