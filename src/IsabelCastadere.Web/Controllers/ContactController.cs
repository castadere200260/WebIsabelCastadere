using IsabelCastadere.Domain.Entities;
using IsabelCastadere.Infrastructure.Persistence;
using IsabelCastadere.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IsabelCastadere.Web.Controllers;

public sealed class ContactController(PortfolioDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await BuildPageAsync(new ContactFormViewModel(), cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(64 * 1024)]
    public async Task<IActionResult> Index(ContactFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(await BuildPageAsync(form, cancellationToken));

        db.ContactMessages.Add(new ContactMessage
        {
            Name = form.Name.Trim(),
            Email = form.Email.Trim(),
            Subject = form.Subject.Trim(),
            Message = form.Message.Trim()
        });
        await db.SaveChangesAsync(cancellationToken);
        TempData["ContactSent"] = "Votre message a bien été enregistré. Isabel pourra le consulter dans son espace d’administration et vous répondre à l’adresse indiquée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<ContactPageViewModel> BuildPageAsync(ContactFormViewModel form, CancellationToken cancellationToken)
    {
        return new ContactPageViewModel
        {
            Form = form,
            Blocks = await db.ContentBlocks.AsNoTracking()
                .Where(x => x.PageKey == "contact" && x.IsPublished)
                .ToDictionaryAsync(x => x.SectionKey, cancellationToken),
            Profile = await db.ArtistProfiles.AsNoTracking().FirstOrDefaultAsync(cancellationToken)
        };
    }
}