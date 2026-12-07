namespace Application.Features.Restaurant.Dtos
{
    public sealed record CartDto
    {
        public Guid Id { get; set; }
        public Guid RestaurantId { get; set; }
        public ICollection<CartItemDto> Items { get; set; } = [];
        public List<AppliedOfferDto> AppliedOffers { get; set; } = [];
        public int ItemsSubtotalPiastres { get; set; }
        public int DiscountTotalPiastres { get; set; }
        public int ItemsTotalPiastres { get; set; }
        public bool CanCheckout { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}