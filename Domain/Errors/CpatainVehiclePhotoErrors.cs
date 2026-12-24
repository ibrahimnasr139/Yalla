using System.Net;

namespace Domain.Errors
{
    public static class CpatainVehiclePhotoErrors
    {
        public static Error ReplacementAlreadyOpen =>
            new("CpatainVehiclePhoto.ReplacementAlreadyOpen", "لقد قدمت طلبًا لاستبدال هذه الصورة بالفعل، والطلب قيد المراجعة حاليًا. يُرجى انتظار نتيجة المراجعة قبل تقديم طلب جديد.", HttpStatusCode.BadRequest);
    }
}