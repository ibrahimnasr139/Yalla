using System.Net;

namespace Domain.Errors
{
    public static class CartItemErrors
    {
        public static Error CartItemNotFound =>
            new("CartItem.CartItemNotFound", "العنصر غير موجود في السلة.", HttpStatusCode.NotFound);

        public static Error InvalidQuantity =>
            new("CartItem.InvalidQuantity", "الكمية يجب أن تكون بين 1 و 20.", HttpStatusCode.BadRequest);
    }
}