using System.Net;

namespace Domain.Errors
{
    public static class MenuItemErrors
    {
        public static Error ItemNotFound =>
            new("MenuItem.NotFound", "العنصر في القائمة غير موجود.", HttpStatusCode.NotFound);

        public static Error ItemUnavailable =>
            new("MenuItem.ItemUnavailable", "العنصر غير متوفر حالياً.", HttpStatusCode.Conflict);
    }
}