using IsabelCastadere.Application.Abstractions;
using IsabelCastadere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace IsabelCastadere.Infrastructure.Persistence;
public sealed class PortfolioRepository(PortfolioDbContext db) : IPortfolioRepository
{
    public async Task<IReadOnlyList<Collection>> GetPublishedCollectionsAsync(CancellationToken cancellationToken = default) => await db.Collections.AsNoTracking().Where(x => x.IsPublished).OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
    public async Task<IReadOnlyList<Photography>> GetPublishedPhotographiesAsync(int take, CancellationToken cancellationToken = default) => await db.Photographies.AsNoTracking().Where(x => x.IsPublished).OrderBy(x => x.SortOrder).Take(Math.Clamp(take, 1, 100)).ToListAsync(cancellationToken);
    public async Task AddContactMessageAsync(ContactMessage message, CancellationToken cancellationToken = default) { db.ContactMessages.Add(message); await db.SaveChangesAsync(cancellationToken); }
}