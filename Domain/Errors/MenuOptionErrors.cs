using System.Net;

namespace Domain.Errors
{
    public static class MenuOptionErrors
    {
        public static Error OptionNotFound =>
            new("MenuOption.OptionNotFound", "الخيار غير موجود", HttpStatusCode.NotFound);

        public static Error InvalidMenuOptions =>
            new("MenuOption.InvalidSelection", "تحديد الخيارات غير صحيح", HttpStatusCode.BadRequest);
    }
}