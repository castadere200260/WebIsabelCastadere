using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Web.Controllers;

public sealed class HomeController(PortfolioDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new SitePageViewModel
        {
            Blocks = await db.ContentBlocks.AsNoTracking()
                .Where(x => x.PageKey == "home" && x.IsPublished)
                .ToDictionaryAsync(x => x.SectionKey, cancellationToken),
            Profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(cancellationToken),
            Collections = await db.Collections.AsNoTracking().Where(x => x.IsPublished)
                .OrderBy(x => x.SortOrder).ToListAsync(cancellationToken)
        };
        return View(model);
    }

    public IActionResult Error() => View();
}