namespace Application.Contracts.Repositories
{
    public interface ICaptainRepository
    {
        Task CreateCaptainAsync(Captain captain, CancellationToken cancellationToken);
        Task<bool> ExistsByUserIdAsync(string userId, CancellationToken cancellationToken);
        Task<Captain?> GetCaptainByUserIdAsync(string userId, CancellationToken cancellationToken);
    }
}