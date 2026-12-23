namespace Application.Helpers
{
    public static class DocumentRequirementsHelper
    {
        public static IReadOnlyCollection<DocumentRequirement> GetRequirements(VehicleType vehicleType)
        {
            return vehicleType switch
            {
                VehicleType.CAR =>
                [
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.NATIONAL_ID,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.DRIVING_LICENSE,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresIssuedAt = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.VEHICLE_REGISTRATION,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresIssuedAt = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.VEHICLE_INSURANCE,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresExpiryDate = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.PROFILE_PHOTO,
                        IsRequired = true
                    }
                ],
                VehicleType.MOTORCYCLE or VehicleType.SCOOTER =>
                [
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.NATIONAL_ID,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.DRIVING_LICENSE,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresIssuedAt = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.VEHICLE_REGISTRATION,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresIssuedAt = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.VEHICLE_INSURANCE,
                        IsRequired = false,
                        RequiresDocumentNumber = true,
                        RequiresExpiryDate = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.PROFILE_PHOTO,
                        IsRequired = true
                    }
                ],
                VehicleType.BICYCLE =>
                [
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.NATIONAL_ID,
                        IsRequired = true,
                        RequiresDocumentNumber = true,
                        RequiresExpiryDate = true,
                        RequiresBackSide = true
                    },
                    new DocumentRequirement()
                    {
                        DocumentType = CaptainDocumentType.PROFILE_PHOTO,
                        IsRequired = true
                    }
                ],
                _ => throw new ArgumentOutOfRangeException(nameof(vehicleType), vehicleType, "Unsupported vehicle type.")
            };
        }
    }
    public sealed class DocumentRequirement
    {
        public CaptainDocumentType DocumentType { get; set; }
        public bool IsRequired { get; set; }
        public bool RequiresDocumentNumber { get; set; }
        public bool RequiresIssuedAt { get; set; }
        public bool RequiresExpiryDate { get; set; }
        public bool RequiresBackSide { get; set; }
    }
}