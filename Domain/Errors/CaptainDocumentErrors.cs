using System.Net;

namespace Domain.Errors
{
    public static class CaptainDocumentErrors
    {
        public static Error ReplacementAlreadyOpen =>
            new Error("CaptainDocument.AlreadyOpen", "أنت قدمت المستند ده بالفعل، وإحنا بنراجعه حاليًا. من فضلك انتظر لحد ما نخلص مراجعته.", HttpStatusCode.BadRequest);
    }
}