namespace Application.Contracts.Geographic
{
    public interface IH3SearchService
    {
        string GetCellId(double latitude, double longitude, int resolution);
        IReadOnlyCollection<string> GetCellsCoveringRadius(double latitude, double longitude, double radiusMeters, int resolution);
    }
}