namespace Application.Features.Auth.Commands.CompleteProfile
{
    public sealed class CompleteProfileCommandValidator : AbstractValidator<CompleteProfileCommand>
    {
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

                        document.RuleFor(x => x.DocumentNumber)
                            .NotEmpty()
                            .WithMessage("Document number is required.")
                            .MaximumLength(100)
                            .WithMessage("Document number cannot exceed 100 characters.");

                        document.RuleFor(x => x.IssuedAt)
                                .LessThan(x => x.ExpiresAt)
                                .WithMessage("Document issue date must be before its expiration date.");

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