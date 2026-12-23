using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class GetUserInformationByIdHandler : BaseHandler, ICommandHandler<GetUserInformationByIdCommand, UserInformationViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetUserInformationByIdHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<UserInformationViewModel> ExecuteAsync(GetUserInformationByIdCommand request)
        {
            // follow getDepartment in Department dropdownlist 
            Guid mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var userQuery = unitOfWork.UserRepository;
            var result = await userQuery.GetQueryWithDeleted()
                .Where(m => m.Id == request.Id)
                .Select(m => new UserInformationViewModel
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    LastLoginDate = m.LastLoginDate,
                    IsActive = m.IsActive,
                    CredentialSourceId = m.CredentialSourceId,
                    ThumbnailPhoto = request.ShouldPhotoIncluded ? m.ThumbnailPhoto : null,
                    Pin = m.Pin,
                    SuperiorLevel1 = m.SuperiorLevel1,
                    DepartmentId = m.DepartmentId,
                    SubDepartmentId = m.SubDepartmentId,
                    LastLoginEnterpriseId = m.LastLoginEnterpriseId,
                    CompanyOid = m.CompanyOid,
                    OracleCompanyName = m.OracleCompanyName,
                    IsDeleted = m.IsDeleted,
                    CredentialSource = m.CredentialSource.DomainName,
                    OpuIds = m.MDEnterpriseUserMappings.Where(t => !t.IsDeleted).Select(t => t.MDEnterpriseId),
                    ListUserRoles = m.Roles.Select(r => r.Role.Name),
                    ListUserRoleIds = m.Roles.Select(r => r.RoleId)
                })
                .FirstOrDefaultAsync();

            if (result != null)
            {
                if (result.ListUserRoles != null)
                    result.IsSystemAdmin = result.ListUserRoles.Contains(Constant.UserRole.SystemAdministrator);

                // Get CompanyOid + OracleCompanyName from OrgaEmployeeBasic
                if (string.IsNullOrEmpty(result.CompanyOid))
                {
                    var employeeBasicObj = await unitOfWork.OracleEmployeeBasicRepository.GetQuery(d => d.Email == result.Email || result.UserName.EndsWith(d.ADUsername))
                        .Select(d => new
                        {
                            CompanyOid = d.CompanyOid,
                            OracleCompanyName = d.CompanyName
                        })
                        .FirstOrDefaultAsync();
                    if (employeeBasicObj != null)
                    {
                        result.CompanyOid = employeeBasicObj.CompanyOid;
                        result.OracleCompanyName = employeeBasicObj.OracleCompanyName;
                    }
                }
                //get department based on selected enterpriseId
                result.DepartmentId = UaucFunctionHelper.GetUserDepartmentId(unitOfWork, result.Id, mdEnterpriseId) ?? result.DepartmentId;
            }
            if (result.LastLoginDate.HasValue)
            {
                result.LastLoginDate = result.LastLoginDate.Value.ToLocalTime();
            }

            return result;
        }
    }
}
