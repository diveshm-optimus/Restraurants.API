using FluentValidation;
using Restraurants.Application.Features.Restraurants.DTOs;

namespace Restraurants.Application.Validators
{
    public class CreateRestraurantDtoValidator : AbstractValidator<CreateRestraurantDTO>
    {
        public CreateRestraurantDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Length(3, 100).WithMessage("Name must be between 3 and 100 characters.");

            // more validation rules can be added here as needed

            //RuleFor(x => x.Location)
            //    .NotEmpty().WithMessage("Location is required.");
        }
    }
}
