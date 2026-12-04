namespace Application.Contracts.Repositories
{
    public interface IParcelOrderRepository
    {
        Task CreateParcelOrderAsync(ParcelOrder parcelOrder, CancellationToken cancellationToken);
    }
}