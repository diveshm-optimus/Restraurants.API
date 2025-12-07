using FluentValidation;
using FluentValidation.Validators;
using Restraurants.Application.Features.Restraurants.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restraurants.Application.Validators
{
    public  class CreateRestraurantCommandValidator: AbstractValidator<CreateRestraurantCommand>
    {
        public CreateRestraurantCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.").MinimumLength(3).WithMessage("Name must be at least 3 characters long.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

            //RuleFor(x => x.City)
            //    .NotEmpty().WithMessage("City is required.")
            //    .MinimumLength(4).WithMessage("City must be at least 4 characters long.")
            //    .MaximumLength(50).WithMessage("City must not exceed 50 characters.");

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category is required.")
                .MinimumLength(4).WithMessage("Category must be at least 4 characters long.")
                .MaximumLength(50).WithMessage("Category must not exceed 50 characters.");

            //RuleFor(x => x.Street)
            //    .NotEmpty().WithMessage("Street is required.")
            //    .MaximumLength(100).WithMessage("Street must not exceed 100 characters.");

            RuleFor(x => x.ContactEmail)
                .NotEmpty().WithMessage("ContactEmail is required.")
                .EmailAddress(EmailValidationMode.AspNetCoreCompatible).WithMessage("ContactEmail must be a valid email address.");
            RuleFor(x => x.PostalCode)
                .NotEmpty().WithMessage("PostalCode is required.")
                .MaximumLength(20).WithMessage("PostalCode must not exceed 20 characters.");
        }
    }
}
