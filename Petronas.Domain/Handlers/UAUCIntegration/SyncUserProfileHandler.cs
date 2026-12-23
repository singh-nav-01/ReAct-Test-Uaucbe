using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler, ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        #region UserProfile


        private async Task<bool> CreateUserIntegrationProfile(UserProfileIntegrationModel request)
        {

            var superiorLevel1Name = StringFormatHelper.AddCredentialSource(request.SuperiorLevel1);
            var superior = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == superiorLevel1Name).FirstOrDefaultAsync();
            if (superior == null)
            {
                superior = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.SuperiorLevel1).FirstOrDefaultAsync();
            }

            var opuId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(m => m.UhseTenantId == request.TenantId)
                .Select(n => n.Id).FirstOrDefaultAsync();

            if (superior != null && !string.IsNullOrEmpty(request.SuperiorLevel1))
            {
                //add role 
                var isInRole = await _userManager.IsInRoleAsync(superior.Id, Constant.UserRole.UAUCReassignmentApprover);

                if (!isInRole)
                {
                    await UserHelper.AddUserRole(unitOfWork, superior.Id, Constant.UserRole.UAUCReassignmentApprover, true);
                }

                await UserHelper.AddEnterpriseUserMapping(unitOfWork, superior.Id, opuId);
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCEndorser, superior.Id, opuId, true);
            }

            var entity = new ApplicationUser
            {
                Id = request.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                SuperiorLevel1 = string.IsNullOrEmpty(request.SuperiorLevel1) ? (Guid?)null : superior != null ? superior.Id : (Guid?)null,
                DisplayName = request.FirstName + " " + request.LastName,
                Email = request.Emails,
                Pin = request.Pin,
                IsActive = request.UserStatus == "Active",
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = request.InsertedBy,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = request.UpdatedBy
            };

            if (!request.IsNonAdUser)
            {
                var credentialSourceId = await unitOfWork.CredentialSourceRepository.GetQuery()
                    .Where(a => a.DomainName.Equals(Constant.DefaultCredentialSource)).Select(b => b.Id)
                    .FirstOrDefaultAsync();
                entity.CredentialSourceId = credentialSourceId;
                entity.UserName = StringFormatHelper.AddCredentialSource(request.UserName);
            }
            else
            {
                entity.UserName = request.UserName;
            }

            if (request.RolesName.Any() && request.RolesName.Contains(Constant.UserRole.UAUCHSEManager))
            {
                request.RolesName = request.RolesName.Select(s => s.Replace(Constant.UserRole.UAUCHSEManager, Constant.UserRole.UAUCDueDateExtensionApprover)).ToList();
            }

            var lstRoleNames = await unitOfWork.RoleRepository.GetQuery()
                .Where(m => request.RolesName.Contains(m.Name))
                .Select(m => m.Name)
                .ToListAsync();

            if (request.IsNonAdUser)
            {
                await unitOfWork.UserRepository.CreateAsync(entity, Constant.DefaultPassword, false);
            }
            else
            {
                unitOfWork.UserRepository.AddWithoutLog(entity);
            }

            AddNewMdEnterpriseUserMappings(opuId, entity);

            await unitOfWork.SaveChangesAsync();

            if (lstRoleNames.Any())
            {
                await AddNewRole(entity, lstRoleNames.ToArray(), opuId);
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        private void AddNewMdEnterpriseUserMappings(Guid newOpuId, ApplicationUser entity)
        {
            if (!unitOfWork.MDEnterpriseUserMappingRepository.GetQuery().Any(t =>
                t.MDEnterpriseId == newOpuId && t.UserId == entity.Id && t.IsActive))
            {
                if (newOpuId != Guid.Empty)
                {
                    unitOfWork.MDEnterpriseUserMappingRepository.Add(new MDEnterpriseUserMapping
                    {
                        MDEnterpriseId = newOpuId,
                        UserId = entity.Id,
                        IsActive = true
                    });
                }
            }
        }

        private async Task<bool> UpdateUserIntegrationProfile(UserProfileIntegrationModel request)
        {
            if (!request.IsNonAdUser)
                request.UserName = StringFormatHelper.AddCredentialSource(request.UserName);
            var user = await unitOfWork.UserRepository.GetQuery(true).Where(m => m.UserName == request.UserName).FirstOrDefaultAsync();

            if (user == null)
            {
                return false;
            }

            var opuId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                                        .Where(m => m.UhseTenantId == request.TenantId)
                                        .Select(n => n.Id).FirstOrDefaultAsync();

            var superiorLevel1Name = StringFormatHelper.AddCredentialSource(request.SuperiorLevel1);
            var superior = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == superiorLevel1Name).FirstOrDefaultAsync();
            if (superior == null)
            {
                superior = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.SuperiorLevel1).FirstOrDefaultAsync();
            }

            if (superior != null)
            {
                //add role 
                var isInRole = await _userManager.IsInRoleAsync(superior.Id, Constant.UserRole.UAUCReassignmentApprover);

                if (!isInRole)
                {
                    await UserHelper.AddUserRole(unitOfWork, superior.Id, Constant.UserRole.UAUCReassignmentApprover, true);
                }

                await UserHelper.AddEnterpriseUserMapping(unitOfWork, superior.Id, opuId);
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCEndorser, superior.Id, opuId, true);
            }

            AddNewMdEnterpriseUserMappings(opuId, user);


            await UpdateRoles(user, request, opuId);

            UpdateUserIntegrationEntityData(user, request, superior);


            unitOfWork.UserRepository.UpdateWithoutLog(user);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        private void UpdateUserIntegrationEntityData(ApplicationUser user, UserProfileIntegrationModel request, ApplicationUser superior)
        {

            user.UserName = request.UserName;
            user.Email = request.Emails;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.DisplayName = !string.IsNullOrEmpty(request.UserName) ? request.UserName : request.FirstName + " " + request.LastName;
            user.IsActive = request.UserStatus == "Active" ? true : false;
            user.SuperiorLevel1 = superior != null ? superior.Id : (Guid?)null;
            user.Pin = request.Pin;
        }

        #endregion

        #region UserRole

        private async Task UpdateRoles(ApplicationUser entity, UserProfileIntegrationModel request, Guid opuId)
        {
            var lstOldRoleNames = await unitOfWork.RoleRepository.GetQuery()
                .Where(m => m.Users.Any(u => u.UserId == entity.Id))
                .Select(m => m.Name)
                .ToListAsync();

            if (request.RolesName.Any() && request.RolesName.Contains(Constant.UserRole.UAUCHSEManager))
            {
                request.RolesName = request.RolesName.Select(s => s.Replace(Constant.UserRole.UAUCHSEManager, Constant.UserRole.UAUCDueDateExtensionApprover)).ToList();
            }

            var lstRoleNames = request.RolesName.Where(t => t.Contains(Constant.ModuleName) || t.Contains("System")).ToList();


            var lstNewRoleNames = await unitOfWork.RoleRepository.GetQuery()
                .Where(d => lstRoleNames.Contains(d.Name))
                .Select(d => d.Name)
                .ToListAsync();



            if (lstOldRoleNames.Contains(Constant.UserRole.BUAdministrator) ||
                lstOldRoleNames.Contains(Constant.UserRole.OPUAdministrator) ||
                   lstOldRoleNames.Contains(Constant.UserRole.SystemAdministrator))
            {
                if (lstOldRoleNames.Contains(Constant.UserRole.BUAdministrator))
                {
                    lstNewRoleNames.Add(Constant.UserRole.BUAdministrator);
                }
                if (lstOldRoleNames.Contains(Constant.UserRole.OPUAdministrator))
                {
                    lstNewRoleNames.Add(Constant.UserRole.OPUAdministrator);
                }
                if (lstOldRoleNames.Contains(Constant.UserRole.SystemAdministrator))
                {
                    lstNewRoleNames.Add(Constant.UserRole.SystemAdministrator);
                }

                var lstAddRoles = lstNewRoleNames.Except(lstOldRoleNames).ToList();
                var lstDeleteRoles = lstOldRoleNames.Except(lstNewRoleNames).ToArray();


                await RemoveExistingRole(entity, lstDeleteRoles);
                await AddNewRole(entity, lstAddRoles.ToArray(), opuId);

            }
            else
            {
                var lstAddRolesNonAdministrator = lstNewRoleNames.Except(lstOldRoleNames).ToList();
                var lstDeleteRolesNonAdministrator = lstOldRoleNames.Except(lstNewRoleNames).ToArray();

                await RemoveExistingRole(entity, lstDeleteRolesNonAdministrator);
                await AddNewRole(entity, lstAddRolesNonAdministrator.ToArray(), opuId);
            }



            //to make sure add role group property for user
            foreach (var roleName in lstRoleNames)
            {
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, roleName,
                    entity.Id, opuId, true);
            }
        }

        private async Task RemoveExistingRole(ApplicationUser user, string[] newRolesName)
        {
            if (newRolesName != null && newRolesName.Length > 0)
            {
                await unitOfWork.UserRepository.RemoveRolesFromUser(user.Id, newRolesName);
            }

        }

        private async Task AddNewRole(ApplicationUser user, string[] newRolesName, Guid opuId)
        {
            if (newRolesName != null && newRolesName.Length > 0)
            {
                await unitOfWork.UserRepository.AddRolesToUser(user.Id, newRolesName);

                //update role and enterprise for endorserid
                foreach (var item in newRolesName.ToArray())
                {
                    await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, item,
                                       user.Id, opuId, true);
                }
            }
        }


        #endregion
    }

}
