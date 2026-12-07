namespace Application.Contracts.Repositories
{
    public interface ICartItemOptionRepository
    {
        Task CreateCartItemOptionsAsync(IEnumerable<CartItemOption> cartItemOptions, CancellationToken cancellationToken);
    }
}