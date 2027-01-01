namespace API.Hubs
{
    public static class OrderHubGroups
    {
        public static string Captain(Guid captainId) => $"order:captain:{captainId}";
        public static string Order(Guid orderId) => $"order:{orderId}";
    }
}