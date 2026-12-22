namespace Application.Features.Auth.Commands.CompleteProfile
{
    public sealed class CompleteProfileCommandValidator : AbstractValidator<CompleteProfileCommand>
    {
        private sealed record DocumentRequirement(bool IsRequired, bool RequiresDocumentNumber, bool RequiresIssuedAt, bool RequiresExpiryDate, bool RequiresBackSide);

        private static readonly IReadOnlyDictionary<VehicleType, IReadOnlyDictionary<CaptainDocumentType, DocumentRequirement>> DocumentRequirements =
            new Dictionary<VehicleType, IReadOnlyDictionary<CaptainDocumentType, DocumentRequirement>>
            {
                [VehicleType.CAR] = CreateRoadVehicleRequirements(insuranceRequired: true),
                [VehicleType.MOTORCYCLE] = CreateRoadVehicleRequirements(insuranceRequired: false),
                [VehicleType.SCOOTER] = CreateRoadVehicleRequirements(insuranceRequired: false),
                [VehicleType.BICYCLE] = new Dictionary<CaptainDocumentType, DocumentRequirement>
                {
                    [CaptainDocumentType.NATIONAL_ID] = new(true, true, false, true, true),
                    [CaptainDocumentType.PROFILE_PHOTO] = new(true, false, false, false, false)
                }
            };

        private static IReadOnlyDictionary<CaptainDocumentType, DocumentRequirement> CreateRoadVehicleRequirements(bool insuranceRequired) =>
            new Dictionary<CaptainDocumentType, DocumentRequirement>
            {
                [CaptainDocumentType.NATIONAL_ID] = new(true, true, false, true, true),
                [CaptainDocumentType.DRIVING_LICENSE] = new(true, true, true, true, true),
                [CaptainDocumentType.VEHICLE_REGISTRATION] = new(true, true, true, true, true),
                [CaptainDocumentType.VEHICLE_INSURANCE] = new(insuranceRequired, true, false, true, false),
                [CaptainDocumentType.PROFILE_PHOTO] = new(true, false, false, false, false)
            };

        public CompleteProfileCommandValidator(ICurrentUser currentUser)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("First name is required.")
                .MaximumLength(50)
                .WithMessage("First name cannot exceed 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Last name is required.")
                .MaximumLength(50)
                .WithMessage("Last name cannot exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Please enter a valid email address.");

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Date of birth must be in the past.");

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage("Invalid gender value.");

            When(x => currentUser.Role == Role.CAPTAIN, () =>
            {
                RuleFor(x => x.Vehicle)
                    .NotNull()
                    .WithMessage("Vehicle information is required for captains.");

                When(x => x.Vehicle is not null, () =>
                {
                    RuleFor(x => x.Vehicle!.Type)
                        .IsInEnum()
                        .WithMessage("Invalid vehicle type.");

                    RuleFor(x => x.Vehicle!.Make)
                        .NotEmpty()
                        .WithMessage("Vehicle make is required.")
                        .MaximumLength(100)
                        .WithMessage("Vehicle make cannot exceed 100 characters.");

                    RuleFor(x => x.Vehicle!.Model)
                        .NotEmpty()
                        .WithMessage("Vehicle model is required.")
                        .MaximumLength(100)
                        .WithMessage("Vehicle model cannot exceed 100 characters.");

                    RuleFor(x => x.Vehicle!.Year)
                        .InclusiveBetween(1900, DateTime.UtcNow.Year + 1)
                        .WithMessage($"Vehicle year must be between 1900 and {DateTime.UtcNow.Year + 1}.");

                    RuleFor(x => x.Vehicle!.Color)
                        .NotEmpty()
                        .WithMessage("Vehicle color is required.")
                        .MaximumLength(50)
                        .WithMessage("Vehicle color cannot exceed 50 characters.");

                    RuleFor(x => x.Vehicle!.PlateNumber)
                        .NotEmpty()
                        .WithMessage("Vehicle plate number is required.")
                        .MaximumLength(20)
                        .WithMessage("Vehicle plate number cannot exceed 20 characters.");
                });

                RuleFor(x => x.VehiclePhotos)
                    .NotNull()
                    .WithMessage("Vehicle photos are required.")
                    .NotEmpty()
                    .WithMessage("At least one vehicle photo is required.");

                RuleForEach(x => x.VehiclePhotos)
                    .ChildRules(photo =>
                    {
                        photo.RuleFor(x => x.PhotoType)
                            .IsInEnum()
                            .WithMessage("Invalid vehicle photo type.");

                        photo.RuleFor(x => x.FileUploadId)
                            .NotEmpty()
                            .WithMessage("Vehicle photo file is required.");
                    });

                RuleFor(x => x.VehiclePhotos)
                    .Must(photos =>
                        photos is null ||
                        photos.Select(x => x.PhotoType).Distinct().Count() == photos.Count)
                    .WithMessage("Vehicle photo types must be unique.");

                RuleFor(x => x.VehicleDocuments)
                    .NotNull()
                    .WithMessage("Vehicle documents are required.")
                    .NotEmpty()
                    .WithMessage("At least one vehicle document is required.");

                RuleForEach(x => x.VehicleDocuments)
                    .ChildRules(document =>
                    {
                        document.RuleFor(x => x.DocumentType)
                            .IsInEnum()
                            .WithMessage("Invalid document type.");

                        document.RuleFor(x => x.Files)
                            .NotNull()
                            .WithMessage("Document files are required.")
                            .NotEmpty()
                            .WithMessage("At least one file is required for each document.");

                        document.RuleForEach(x => x.Files)
                            .ChildRules(file =>
                            {
                                file.RuleFor(x => x.Side)
                                    .IsInEnum()
                                    .WithMessage("Invalid document file side.");

                                file.RuleFor(x => x.FileUploadId)
                                    .NotEmpty()
                                    .WithMessage("Document file is required.");
                            });

                        document.RuleFor(x => x.Files)
                            .Must(files =>
                                files is null ||
                                files.Select(x => x.Side).Distinct().Count() == files.Count)
                            .WithMessage("Document file sides must be unique.");
                    });

                RuleFor(x => x.VehicleDocuments)
                    .Must(documents =>
                        documents is null ||
                        documents.Select(x => x.DocumentType).Distinct().Count() == documents.Count)
                    .WithMessage("Document types must be unique.");

                RuleFor(x => x)
                    .Custom((command, context) =>
                    {
                        if (command.Vehicle is null || !DocumentRequirements.TryGetValue(command.Vehicle.Type, out var requirements))
                            return;

                        var documents = command.VehicleDocuments ?? [];
                        foreach (var (documentType, requirement) in requirements)
                        {
                            if (requirement.IsRequired && documents.All(document => document.DocumentType != documentType))
                                context.AddFailure(nameof(command.VehicleDocuments), $"{documentType} is required for {command.Vehicle.Type}.");
                        }

                        foreach (var document in documents)
                        {
                            if (!requirements.TryGetValue(document.DocumentType, out var requirement))
                            {
                                context.AddFailure(nameof(command.VehicleDocuments), $"{document.DocumentType} is not supported for {command.Vehicle.Type}.");
                                continue;
                            }

                            if (requirement.RequiresDocumentNumber && string.IsNullOrWhiteSpace(document.DocumentNumber))
                                context.AddFailure(nameof(command.VehicleDocuments), $"Document number is required for {document.DocumentType}.");
                            else if (!string.IsNullOrWhiteSpace(document.DocumentNumber) && document.DocumentNumber.Length > 100)
                                context.AddFailure(nameof(command.VehicleDocuments), "Document number cannot exceed 100 characters.");

                            if (requirement.RequiresIssuedAt && document.IssuedAt is null)
                                context.AddFailure(nameof(command.VehicleDocuments), $"Issue date is required for {document.DocumentType}.");

                            if (requirement.RequiresExpiryDate && document.ExpiresAt is null)
                                context.AddFailure(nameof(command.VehicleDocuments), $"Expiration date is required for {document.DocumentType}.");

                            if (document.IssuedAt is not null && document.ExpiresAt is not null && document.IssuedAt >= document.ExpiresAt)
                                context.AddFailure(nameof(command.VehicleDocuments), "Document issue date must be before its expiration date.");

                            if (requirement.RequiresBackSide)
                            {
                                if (document.Files is null || document.Files.All(file => file.Side != SideType.FRONT))
                                    context.AddFailure(nameof(command.VehicleDocuments), $"Front side file is required for {document.DocumentType}.");

                                if (document.Files is null || document.Files.All(file => file.Side != SideType.BACK))
                                    context.AddFailure(nameof(command.VehicleDocuments), $"Back side file is required for {document.DocumentType}.");
                            }
                        }
                    });


                RuleFor(x => x)
                    .Must(command =>
                    {
                        var fileIds = (command.VehiclePhotos ?? [])
                            .Select(x => x.FileUploadId)
                            .Concat(
                                (command.VehicleDocuments ?? [])
                                    .Where(x => x.Files is not null)
                                    .SelectMany(x => x.Files)
                                    .Select(x => x.FileUploadId));

                        return fileIds.Distinct().Count() == fileIds.Count();
                    })
                    .WithMessage("The same uploaded file cannot be used more than once.");
            });
        }
    }
}