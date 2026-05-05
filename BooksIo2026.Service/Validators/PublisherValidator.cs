using BooksIo2026.Entities;
using FluentValidation;

namespace BooksIo2026.Service.Validators
{
    public class PublisherValidator : AbstractValidator<Publisher>
    {
        public PublisherValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MinimumLength(3)
                .MaximumLength(100)
                .WithMessage("Name must be between 3 and 100 characters");

            RuleFor(p => p.Country)
                .NotEmpty()
                .WithMessage("Country is required")
                .MinimumLength(3)
                .MaximumLength(100)
                .WithMessage("Country must be between 3 and 100 characters");

            RuleFor(p => p.FoundedDate)
                .LessThanOrEqualTo(DateTime.Today)
                .WithMessage("Founded Date cannot be in the future");

            RuleFor(p => p.Email)
                .EmailAddress()
                .When(p => !string.IsNullOrWhiteSpace(p.Email))
                .WithMessage("Email is not valid");
        }
    }
}

