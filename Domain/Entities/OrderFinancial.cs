using Domain.Abstractions;

namespace Domain.Entities
{
    public sealed class OrderFinancial : IAuditable
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public int GrossFarePiastres { get; set; }
        public int CommissionRateBasisPoints { get; set; }
        public int CommissionAmountPiastres { get; set; }
        public int CaptainNetAmountPiastres { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CalculatedAt { get; set; }
        public Guid CaptainId { get; set; }
        public Captain Captain { get; set; } = default!;
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = default!;
    }
}