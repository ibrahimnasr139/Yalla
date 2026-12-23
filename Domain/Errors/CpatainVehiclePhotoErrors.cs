using System.Net;

namespace Domain.Errors
{
    public static class CpatainVehiclePhotoErrors
    {
        public static Error ReplacementAlreadyOpen =>
            new("CpatainVehiclePhoto.ReplacementAlreadyOpen", "يوجد طلب استبدال مفتوح بالفعل لهذا النوع من الصوره.", HttpStatusCode.BadRequest);
    }
}