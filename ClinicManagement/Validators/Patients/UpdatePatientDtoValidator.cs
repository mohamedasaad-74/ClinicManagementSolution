using ClinicManagement.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Validators.Patients
{
    public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDto>
    {
        public UpdatePatientDtoValidator()
        {
            RuleFor(p => p.FullName).NotEmpty().Length(3, 100);

            RuleFor(p => p.Phone)
                .NotEmpty().Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage($"Enter a valid egyptian mobile number");

            RuleFor(p => p.Email).EmailAddress().MaximumLength(100)
                .When(p => !string.IsNullOrWhiteSpace(p.Email));

            RuleFor(p => p.DateOfBirth)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage($"Date of birth must be in past or today");

            RuleFor(p => p.Gender).IsInEnum();
        }
    }
}