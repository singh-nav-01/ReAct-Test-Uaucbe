using FluentValidation;
using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Identity;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.IGA
{
    public class IgaUpdateUserCommand : ICommand
    {
        public Guid? Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName { get; set; }
        public Guid? CredentialSourceId { get; set; }

    }

    public class IgaUpdateUserValidator : AbstractValidator<IgaUpdateUserCommand>
    {
        public IgaUpdateUserValidator()
        {
            RuleFor(t => t.UserName).NotNull().NotEmpty();
            RuleFor(t => t.FirstName).NotNull().NotEmpty();
            RuleFor(t => t.LastName).NotNull().NotEmpty();
            RuleFor(t => t.Email).NotNull().NotEmpty().EmailAddress();
        }
    }

    public class IgaUpdateUserHandler : BaseHandler, ICommandHandler<IgaUpdateUserCommand, AppResult<Guid>>
    {
        public bool EndorsementWorkflow { get; set; } = true;

        public IgaUpdateUserHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<AppResult<Guid>> ExecuteAsync(IgaUpdateUserCommand request)
        {
            var validator = await new IgaUpdateUserValidator().ValidateAsync(request);

            if (!validator.IsValid)
            {
                return AppResult<Guid>.Fail(validator.Errors);
            }

            var isUpdating = false;
            var user = new ApplicationUser();

            if (request.CredentialSourceId.HasValue)
            {
                var credentialSource =
                    await unitOfWork.CredentialSourceRepository.GetByIdAsync(request.CredentialSourceId.Value);

                if (credentialSource is null)
                {
                    return AppResult<Guid>.Fail("Credential Source not found");
                }
            }

            if (request.Id.HasValue)
            {
                user = await unitOfWork.UserRepository.GetByIdAsync(request.Id.Value);
                if (user is null)
                {
                    return AppResult<Guid>.Fail("User not found");
                }

                isUpdating = true;
            }

            user.UserName = request.UserName;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.DisplayName = request.DisplayName;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.CredentialSourceId = request.CredentialSourceId;

            if (isUpdating)
            {
                unitOfWork.UserRepository.Update(user);
                await unitOfWork.SaveChangesAsync();
            }
            else
            {
                user.Id = Guid.NewGuid();
                user.InsertedAt = DateTime.Now;
                user.UpdatedAt = DateTime.Now;

                await unitOfWork.UserRepository.CreateAsync(user);
            }


            return AppResult<Guid>.Ok(user.Id);
        }

    }
}
