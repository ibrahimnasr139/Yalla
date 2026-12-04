using System.Net;

namespace Domain.Errors
{
    public static class PassengerErrors
    {
        public static Error PassengerNotFound =>
            new("Passenger.PassengerNotFound", "الراكب غير موجود.", HttpStatusCode.NotFound);
    }
}