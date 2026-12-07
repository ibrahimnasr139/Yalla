namespace Application.Contracts.Repositories
{
    public interface IMenuOptionRepository
    {
        Task<MenuOption?> GetMenuOptionAsync(Guid menuOptionId, CancellationToken cancellationToken);
    }
}