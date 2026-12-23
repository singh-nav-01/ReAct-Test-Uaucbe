using Petronas.Data.Infrastructure;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.ImportTemplates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    public class ImportUsersToUpdateDepartmentHandler : BaseHandler
    {
        #region Constructor

        public ImportUsersToUpdateDepartmentHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<ImportUsersToUpdateDepartmentViewModel> ExecuteAsync(List<UsersExportTemplate> userRows, Guid enterpriseId)
        {
            var userUpdateCount = 0;

            // Get list user belong current opu
            var users = unitOfWork.UserRepository.GetQuery().Where(t => t.MDEnterpriseUserMappings.Any(m => m.MDEnterpriseId == enterpriseId) && string.IsNullOrEmpty(t.UserName) == false).ToList();

            try
            {
                foreach (var userRow in userRows)
                {
                    foreach (var user in users)
                    {
                        if (user.UserName.Contains(userRow.UserName) && user.Email.Contains(userRow.Email))
                        {
                            user.DepartmentId = userRow.DepartmentId;
                            unitOfWork.UserRepository.Update(user);

                            UaucFunctionHelper.UpdateUserDepartment(unitOfWork, user.Id, userRow.DepartmentId, enterpriseId);

                            userUpdateCount++;
                            break;
                        }
                    }
                }
                await unitOfWork.SaveChangesAsync();

                return new ImportUsersToUpdateDepartmentViewModel()
                {
                    Message = String.Format("{0} users are updated Department", userUpdateCount)
                };
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
