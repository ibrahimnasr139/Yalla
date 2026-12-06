namespace Application.Contracts.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartAsync(Guid passengerId, Guid storeId, CancellationToken cancellationToken);
    }
}