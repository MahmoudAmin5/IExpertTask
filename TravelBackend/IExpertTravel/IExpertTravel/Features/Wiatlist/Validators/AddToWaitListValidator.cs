using FluentValidation;
using IExpertTravel.Features.Wiatlist.Dtos.Requests;

namespace IExpertTravel.Features.Wiatlist.Validators
{
    public class AddToWaitListValidator : AbstractValidator<WaitlistRequestDto>
    {
        public AddToWaitListValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Full Name is required.");
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
            RuleFor(x => x.Destination).NotEmpty().WithMessage("Please select a destination.");
            RuleFor(x => x.GroupSize).GreaterThan(0).WithMessage("Group size must be at least 1.");
        }
    }
}
