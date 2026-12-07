namespace Application.Contracts.Repositories
{
    public interface IMenuItemRepository
    {
        Task<MenuItem?> GetMenuItemAsync(Guid menuItemId, CancellationToken cancellationToken);
    }
}