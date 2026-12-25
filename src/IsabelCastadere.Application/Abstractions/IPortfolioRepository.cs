using IsabelCastadere.Domain.Entities;
namespace IsabelCastadere.Application.Abstractions;
public interface IPortfolioRepository
{
    Task<IReadOnlyList<Collection>> GetPublishedCollectionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Photography>> GetPublishedPhotographiesAsync(int take, CancellationToken cancellationToken = default);
    Task AddContactMessageAsync(ContactMessage message, CancellationToken cancellationToken = default);
}