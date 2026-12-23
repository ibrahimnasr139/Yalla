using System.Net;

namespace Domain.Errors
{
    public static class CaptainDocumentErrors
    {
        public static Error ReplacementAlreadyOpen =>
            new Error("CaptainDocument.AlreadyOpen", "يوجد طلب استبدال مفتوح بالفعل لهذا النوع من المستندات.", HttpStatusCode.BadRequest);
    }
}