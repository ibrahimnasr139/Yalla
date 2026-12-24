using System.Net;

namespace Domain.Errors
{
    public static class CpatainVehicleErrors
    {
        public static Error VehicleNotFound =>
           new("CpatainVehicle.VehicleNotFound", "المركبة غير موجودة.", HttpStatusCode.NotFound);

        public static Error CaptainVehicleNotVerified =>
            new("CpatainVehicle.VehicleNotVerified", "لم يتم التحقق من المركبة الخاصة بالكابتن بعد.", HttpStatusCode.Forbidden);
    }
}