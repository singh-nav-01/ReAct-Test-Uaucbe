using Microsoft.AspNet.Identity;
using Petronas.Core.Command;
using Petronas.Core.Model;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.User;
using Petronas.Domain.ViewModel.User;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class UserService : BaseService, IUserService
    {
        private readonly IPetronasUnitOfWork _unitOfWork;
        public UserService(ICommandProcessor commandProcessor, IPetronasUnitOfWork unitOfWork) : base(commandProcessor)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<UserViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, UserViewModel>(request);
        }

        public Task<PaginatedResult<UserInformationViewModel>> SearchAsync(SearchUserCommand request)
        {
            return commandProcessor.ProcessAsync<SearchUserCommand, PaginatedResult<UserInformationViewModel>>(request);
        }

        public Task<PaginatedResult<UserInformationViewModel>> FilterUserAsync(FilterUserCommand request)
        {
            return commandProcessor.ProcessAsync<FilterUserCommand, PaginatedResult<UserInformationViewModel>>(request);
        }

        public Task<UserViewModel> CreateAsync(CreateUserProfileCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUserProfileCommand, UserViewModel>(request);
        }

        public Task<AppResult<bool>> CreateUpdateUser(CreateUpdateUserCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateUserCommand, AppResult<bool>>(request);
        }

        public Task<UserViewModel> UpdateAsync(UpdateUserProfileCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateUserProfileCommand, UserViewModel>(request);
        }

        public Task<UserViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, UserViewModel>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<ApplicationUser> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<ApplicationUser>, int>(request);
        }

        public Task<IEnumerable<string>> GetUserRoles(GetUserRolesCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserRolesCommand, IEnumerable<string>>(request);
        }

        public Task<UserInformationClaimModel> GetUserInformation(GetUserInformationCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserInformationCommand, UserInformationClaimModel>(request);
        }

        public Task<UserViewModel> GetUserInformationByEmail(GetByEmailCommand request)
        {
            return commandProcessor.ProcessAsync<GetByEmailCommand, UserViewModel>(request);
        }

        public Task<UserInformationViewModel> GetUserRolesById(GetUserRolesByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserRolesByIdCommand, UserInformationViewModel>(request);
        }

        public Task<UserInformationViewModel> GetUserInformationByUsername(GetUserInformationByUsernameCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserInformationByUsernameCommand, UserInformationViewModel>(request);
        }
        public Task<UserInformationViewModel> GetUserInformationById(GetUserInformationByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserInformationByIdCommand, UserInformationViewModel>(request);
        }

        public Task<string> GetDepartmentUserByEmail(GetUserDepartmentByEmailCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserDepartmentByEmailCommand, string>(request);
        }


        public Task<bool> DeleteUserInformationById(DeleteUserInformationByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteUserInformationByIdCommand, bool>(request);
        }

        public Task<bool> UpdateProfileAvatar(UpdateProfileAvatarCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateProfileAvatarCommand, bool>(request);
        }

        public Task<UserPhotoViewModel> GetProfilePicture(GetProfilePictureCommand cmd)
        {
            return commandProcessor.ProcessAsync<GetProfilePictureCommand, UserPhotoViewModel>(cmd);
        }

        public Task<bool> CreatePinAsync(CreatePinCommand request)
        {
            return commandProcessor.ProcessAsync<CreatePinCommand, bool>(request);
        }

        public Task<bool> UpdatePinAsync(UpdatePinCommand request)
        {
            return commandProcessor.ProcessAsync<UpdatePinCommand, bool>(request);
        }

        public Task<bool> VerifyPinAsync(VerifyPinCommand request)
        {
            return commandProcessor.ProcessAsync<VerifyPinCommand, bool>(request);
        }

        public Task<ResetPinViewModel> ResetPinAsync(ResetPinCommand requset)
        {
            return commandProcessor.ProcessAsync<ResetPinCommand, ResetPinViewModel>(requset);
        }

        public Task<bool> CheckCurrentUserHasRoleAndOpuIdAsync(CheckCurrentUserHasRoleAndOpuIdCommand request)
        {
            return commandProcessor.ProcessAsync<CheckCurrentUserHasRoleAndOpuIdCommand, bool>(request);
        }

        public Task<int> TriggerDuplicateUsersAsync(TriggerDuplicateUsersCommand request)
        {
            return commandProcessor.ProcessAsync<TriggerDuplicateUsersCommand, int>(request);
        }

        public Task<int> TriggerAddUserRolesAsync(TriggerAddUserRolesCommand request)
        {
            return commandProcessor.ProcessAsync<TriggerAddUserRolesCommand, int>(request);
        }

        public Task<int> TriggerAddResumptionAuthorityFromEndorserAsync(TriggerAddResumptionAuthorityFromEndorserCommand request)
        {
            return commandProcessor.ProcessAsync<TriggerAddResumptionAuthorityFromEndorserCommand, int>(request);
        }

        public Task<bool> UpdateLastLoginEnterpriseAsycn(UpdateLastLoginEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateLastLoginEnterpriseCommand, bool>(request);
        }

        public async Task<IdentityResult> ResetPasswordAsync(UserResetPasswordCommand command)
        {
            return await _unitOfWork.UserRepository.ResetPasswordAsync(command.Email
                , command.NewPassword);
        }

        public Task<bool> CheckShowFiveStarByUser(CheckShowFiveStarByUserCommand request)
        {
            return commandProcessor.ProcessAsync<CheckShowFiveStarByUserCommand, bool>(request);
        }

        public Task<bool> UpdateUserLastActiveDate()
        {
            return commandProcessor.ProcessAsync<UpdateUserLastActiveDateCommand, bool>(new UpdateUserLastActiveDateCommand());
        }

        public Task<Guid?> GetUserDepartmentOpu(GetUserDepartmentOpuCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserDepartmentOpuCommand, Guid?>(request);
        }
    }
}
