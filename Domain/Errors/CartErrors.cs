using System.Net;

namespace Domain.Errors
{
    public static class CartErrors
    {
        public static Error CartNotFoundOrEmpty =>
            new("Cart.CartNotFoundOrEmpty", "لم يتم العثور على السلة أو أنها فارغة.", HttpStatusCode.NotFound);

        public static Error CartContainsUnavailableItems =>
            new("Cart.CartContainsUnavailableItems", "تحتوي السلة على عناصر غير متوفرة.", HttpStatusCode.BadRequest);
    }
}