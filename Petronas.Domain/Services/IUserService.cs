using Microsoft.AspNet.Identity;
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

namespace Petronas.Domain.Services
{
    public interface IUserService
    {
        Task<UserViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<UserInformationViewModel>> SearchAsync(SearchUserCommand request);
        Task<PaginatedResult<UserInformationViewModel>> FilterUserAsync(FilterUserCommand request);
        Task<UserViewModel> CreateAsync(CreateUserProfileCommand request);
        Task<AppResult<bool>> CreateUpdateUser(CreateUpdateUserCommand request);
        Task<bool> DeleteUserInformationById(DeleteUserInformationByIdCommand request);
        Task<UserViewModel> UpdateAsync(UpdateUserProfileCommand request);
        Task<UserViewModel> DeleteAsync(DeleteByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<ApplicationUser> request);
        Task<IEnumerable<string>> GetUserRoles(GetUserRolesCommand request);
        Task<UserInformationClaimModel> GetUserInformation(GetUserInformationCommand request);
        Task<UserInformationViewModel> GetUserInformationById(GetUserInformationByIdCommand request);
        Task<string> GetDepartmentUserByEmail(GetUserDepartmentByEmailCommand request);
        Task<UserViewModel> GetUserInformationByEmail(GetByEmailCommand request);
        Task<UserInformationViewModel> GetUserRolesById(GetUserRolesByIdCommand request);
        Task<UserInformationViewModel> GetUserInformationByUsername(GetUserInformationByUsernameCommand request);
        Task<bool> UpdateProfileAvatar(UpdateProfileAvatarCommand request);
        Task<UserPhotoViewModel> GetProfilePicture(GetProfilePictureCommand cmd);
        Task<bool> CreatePinAsync(CreatePinCommand request);
        Task<bool> UpdatePinAsync(UpdatePinCommand request);
        Task<bool> VerifyPinAsync(VerifyPinCommand request);
        Task<ResetPinViewModel> ResetPinAsync(ResetPinCommand requset);
        Task<bool> CheckCurrentUserHasRoleAndOpuIdAsync(CheckCurrentUserHasRoleAndOpuIdCommand request);
        Task<int> TriggerDuplicateUsersAsync(TriggerDuplicateUsersCommand request);
        Task<int> TriggerAddUserRolesAsync(TriggerAddUserRolesCommand request);
        Task<int> TriggerAddResumptionAuthorityFromEndorserAsync(TriggerAddResumptionAuthorityFromEndorserCommand request);
        Task<bool> UpdateLastLoginEnterpriseAsycn(UpdateLastLoginEnterpriseCommand request);
        Task<IdentityResult> ResetPasswordAsync(UserResetPasswordCommand request);
        Task<bool> CheckShowFiveStarByUser(CheckShowFiveStarByUserCommand request);
        Task<bool> UpdateUserLastActiveDate();
        Task<Guid?> GetUserDepartmentOpu(GetUserDepartmentOpuCommand request);
    }
}
