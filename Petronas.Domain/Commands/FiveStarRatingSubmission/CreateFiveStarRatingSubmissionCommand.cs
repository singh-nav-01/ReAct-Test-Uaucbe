using FluentValidation;
using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands
{
    public class FiveStarRatingSubmissionCommand : ICommand
    {
        public int Rate { get; set; }
        public Guid CurrentUserId { get; set; }
        public string Comment { get; set; }
        public string ProductName { get; set; }
        public string UserEmail { get; set; }
    }

    public class FiveStarRatingSubmissionValidator : AbstractValidator<FiveStarRatingSubmissionCommand>
    {
        public FiveStarRatingSubmissionValidator()
        {
            RuleFor(t => t.Rate).InclusiveBetween(0, 5);
            RuleFor(t => t.ProductName).NotNull().NotEmpty();
            //RuleFor(t => t.UserEmail).EmailAddress().NotEmpty();
        }
    }
}
