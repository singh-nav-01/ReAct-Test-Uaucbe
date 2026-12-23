using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;

namespace Petronas.Domain.Handlers.User
{
    public class CreateUpdateUserHandler : BaseHandler, ICommandHandler<CreateUpdateUserCommand, AppResult<bool>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;

        public CreateUpdateUserHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<AppResult<bool>> ExecuteAsync(CreateUpdateUserCommand request)
        {
            Guid selectedEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.Id != Guid.Empty || request.UserName == Constant.UserName.SystemAdmin)
            {
                var result = await UpdateUserProfile(request, selectedEnterpriseId);
                return result;
            }
            else
            {
                var result = await CreateUserProfile(request, selectedEnterpriseId);
                return result;
            }
        }

        private async Task<AppResult<bool>> CreateUserProfile(CreateUpdateUserCommand request, Guid selectedEnterpriseId)
        {
            if (request.CredentialSourceId.HasValue)
            {
                request.UserName = TryAddDomainToUserName(request.UserName, request.CredentialSourceId);
            }
            else
            {
                var getUserInfo = TryAddDomainToUserName(request.UserName, request.CredentialSource);
                request.UserName = getUserInfo.UserName;

                if (!request.CredentialSourceId.HasValue)
                    request.CredentialSourceId = getUserInfo.CredentialSourceId;
            }

            var existing = await unitOfWork.UserRepository.GetQuery().AnyAsync(a => a.UserName == request.UserName || (!string.IsNullOrEmpty(request.Email) && a.Email == request.Email));
            if (existing)
            {
                return AppResult<bool>.Fail("User profile already exists. Unable to create a new profile.");
            }
            else
            {
                existing = await unitOfWork.UserRepository.GetQueryWithDeleted().AnyAsync(a => a.UserName == request.UserName || (!string.IsNullOrEmpty(request.Email) && a.Email == request.Email));
                if (existing)
                {
                    return AppResult<bool>.Fail("This user profile has been deleted. Please contact the administrator for assistance.");
                }
                unitOfWork.EnableFilter();
            }

            var superiorLevel1 = new UserInformationViewModel();
            if (!string.IsNullOrEmpty(request.SuperiorLevel1UserName))
            {
                superiorLevel1 = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.SuperiorLevel1, request.SuperiorLevel1UserName,
                                    request.SuperiorLevel1DisplayName, request.SuperiorLevel1Email, request.SuperiorLevel1FirstName, request.SuperiorLevel1LastName);
            }

            var currentDateTime = DateTime.Now;
            var currentUser = _signInManager.CurrentUser;
            var currentUserId = _signInManager.CurrentUserId;

            var entity = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = request.UserName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DisplayName = !string.IsNullOrEmpty(request.DisplayName) ? request.DisplayName : request.FirstName + " " + request.LastName,
                Email = request.Email,
                CredentialSourceId = request.CredentialSourceId,
                Pin = Constant.DefaultPin,
                CompanyOid = request.CompanyOid,
                DepartmentId = request.DepartmentId,
                IsActive = request.IsActive,
                IsDeleted = false,
                InsertedAt = currentDateTime,
                InsertedById = currentUserId,
                UpdatedAt = currentDateTime,
                UpdatedById = currentUserId,
                LastLoginDate = currentDateTime,
                ThumbnailPhoto = request.ThumbnailPhoto,
                SubDepartmentId = request.SubDepartmentId
            };

            UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.Id, request.DepartmentId, selectedEnterpriseId, true);

            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                // check previous CompanyOid orga
                var oracleCompanyOid = await unitOfWork.OracleEmployeeBasicRepository.GetQuery(d => d.Email == currentUser.Email || currentUser.UserName.EndsWith(d.ADUsername))
                       .Select(d => d.CompanyOid)
                       .FirstOrDefaultAsync();
                if (oracleCompanyOid == request.CompanyOid)
                {
                    entity.CompanyOid = null;
                    entity.OracleCompanyName = null;
                }
                else
                {
                    entity.OracleCompanyName = await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Oid == request.CompanyOid).Select(d => d.Name).FirstOrDefaultAsync();
                }
            }
            else
                entity.OracleCompanyName = null;

            var lstRoleNames = new List<string>();

            if (request.IsSelfRegistration)
                lstRoleNames.Add(Constant.UserRole.UAUCReporter);

            if (request.IsUserAdCreateNew)
            {
                var entityCredentialSource = unitOfWork.CredentialSourceRepository.GetQuery().FirstOrDefault(x => x.DomainName == request.CredentialSource);
                if (entityCredentialSource != null)
                {
                    entity.CredentialSourceId = entityCredentialSource.Id;
                }
                entity.IsActive = true;
            }
            else
            {
                if (request.UserRoles != null && request.UserRoles.Any())
                    lstRoleNames = await unitOfWork.RoleRepository.GetQuery()
                     .Where(m => request.UserRoles.Contains(m.Id))
                     .Select(m => m.Name)
                     .ToListAsync();
            }

            //if (request.IsSystemAdmin)
            //{
            //    lstRoleNames.Add(Constant.UserRole.SystemAdministrator);
            //}

            if (!string.IsNullOrEmpty(superiorLevel1.UserName))
            {
                entity.SuperiorLevel1 = superiorLevel1.Id;

                //add default role and enterprise
                if (entity.SuperiorLevel1.HasValue)
                {
                    var isInRoleViewer = await _userManager.IsInRoleAsync(entity.SuperiorLevel1.Value, Constant.UserRole.UAUCViewer);
                    if (!isInRoleViewer)
                    {
                        await UserHelper.AddUserRole(unitOfWork, entity.SuperiorLevel1.Value, Constant.UserRole.UAUCViewer);
                    }
                    if (request.OpuIds != null)
                    {
                        var roleQuery = unitOfWork.RoleRepository.GetQuery();
                        var roleGroupPropertyQuery = unitOfWork.MDRoleGroupPropertyRepository
                            .GetQuery();
                        var roleGroupPropertyUserMappingQuery = unitOfWork.RoleGroupPropertyUserMappingRepository
                                .GetQuery();
                        var mdEnterpriseQuery = unitOfWork.MDEnterpriseRepository.GetQuery();

                        foreach (var opuId in request.OpuIds)
                        {
                            await UserHelper.AddEnterpriseUserMapping(unitOfWork, entity.SuperiorLevel1.Value, opuId);
                            await UserHelper.CustomAddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCViewer, entity.SuperiorLevel1.Value, opuId, roleQuery, roleGroupPropertyQuery, roleGroupPropertyUserMappingQuery, mdEnterpriseQuery);
                        }
                        await unitOfWork.SaveChangesAsync();
                    }
                }
            }
            else
            {
                entity.SuperiorLevel1 = request.SuperiorLevel1;
            }

            if (request.CredentialSourceId == null)
            {
                await unitOfWork.UserRepository.CreateAsync(entity, Constant.DefaultPassword);
            }
            else
            {
                unitOfWork.UserRepository.Add(entity);
            }

            AddNewMdEnterpriseUserMappings(request.OpuIds, entity);

            await unitOfWork.SaveChangesAsync();


            if (lstRoleNames.Any())
            {
                await AddNewRole(entity, lstRoleNames.ToArray());
            }

            //to make sure add role group property for user
            if (request.OpuIds != null)
            {
                var listParentIds = unitOfWork.MDEnterpriseRepository
                        .GetQuery()
                        .Where(c => c.EnterpriseParentId.HasValue)
                        .Select(c => c.EnterpriseParentId.Value).ToList();

                var childOpuIds = request.OpuIds.Except(listParentIds).ToList();

                if (request.IsSelfRegistration)
                {
                    var roleIds = await unitOfWork.RoleRepository.GetQuery()
                       .Where(m => lstRoleNames.Contains(m.Name))
                       .Select(m => m.Id)
                       .ToListAsync();

                    request.UserRoles = new List<Guid>();
                    request.UserRoles.AddRange(roleIds);
                }

                AddRoleGroupPropertyForUser(request.UserRoles, childOpuIds, entity.Id);

                //foreach (var roleName in lstRoleNames.ToArray())
                //{

                //    foreach (var opuId in childOpuIds)
                //    {
                //        await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, roleName,
                //        entity.Id, opuId);
                //    }
                //}
            }

            await unitOfWork.SaveChangesAsync();
            //unitOfWork.SaveChangesWithoutDetail();

            return AppResult<bool>.Ok(true);
        }

        private void AddNewMdEnterpriseUserMappings(List<Guid> newOpuIds, ApplicationUser entity)
        {
            if (newOpuIds != null && newOpuIds.Count > 0)
            {
                foreach (var opuId in newOpuIds)
                {
                    unitOfWork.MDEnterpriseUserMappingRepository.Add(new MDEnterpriseUserMapping
                    {
                        MDEnterpriseId = opuId,
                        UserId = entity.Id,
                        IsActive = true,
                    });
                }
            }
        }

        private void UpdateMdEnterpriseUserMapping(CreateUpdateUserCommand request, ApplicationUser user)
        {
            if (request.OpuIds == null) return;

            var currentOpuIds = user.MDEnterpriseUserMappings != null ?
                user.MDEnterpriseUserMappings.Select(t => t.MDEnterpriseId).ToList()
                : new List<Guid>();

            var newOpuIds = request.OpuIds.Except(currentOpuIds).ToList();
            AddNewMdEnterpriseUserMappings(newOpuIds, user);

            var shouldDeleteOpuIds = currentOpuIds.Except(request.OpuIds).ToList();
            if (shouldDeleteOpuIds.Any())
            {
                RemoveMdEnterpriseUserMappings(user, shouldDeleteOpuIds);
            }
        }

        private void RemoveMdEnterpriseUserMappings(ApplicationUser user, List<Guid> shouldDeleteOpuIds)
        {
            foreach (var opuUserMapping in user.MDEnterpriseUserMappings.Where(t => shouldDeleteOpuIds.Contains(t.MDEnterpriseId)).ToList())
            {
                unitOfWork.MDEnterpriseUserMappingRepository.Delete(opuUserMapping);
            }
        }

        private async Task<AppResult<bool>> UpdateUserProfile(CreateUpdateUserCommand request, Guid selectedEnterpriseId)
        {
            var user = await unitOfWork.UserRepository.GetQueryWithDeleted().Where(m => m.Id == request.Id).FirstOrDefaultAsync();
            if (user == null)
            {
                return AppResult<bool>.Fail("User not found");
            }

            //
            await UpdateRoles(user, request);
            await unitOfWork.SaveChangesAsync();

            user.CredentialSourceId = request.CredentialSourceId;
            request.UserName = TryAddDomainToUserName(request.UserName, request.CredentialSourceId);
            user.UserName = request.UserName;
            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.IsActive = request.IsActive;
            user.CompanyOid = request.CompanyOid;
            user.DepartmentId = request.DepartmentId;
            user.SubDepartmentId = request.SubDepartmentId;
            user.DisplayName = !string.IsNullOrEmpty(request.DisplayName) ? request.DisplayName : request.FirstName + " " + request.LastName;
            user.IsDeleted = request.IsDeleted;

            UaucFunctionHelper.UpdateUserDepartment(unitOfWork, user.Id, request.DepartmentId, selectedEnterpriseId, true);

            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                var currentUser = _signInManager.CurrentUser;
                var oracleCompanyOid = await unitOfWork.OracleEmployeeBasicRepository.GetQuery(d => d.Email == currentUser.Email || currentUser.UserName.EndsWith(d.ADUsername))
                       .Select(d => d.CompanyOid)
                       .FirstOrDefaultAsync();
                if (oracleCompanyOid == request.CompanyOid)
                {
                    user.CompanyOid = null;
                    user.OracleCompanyName = null;
                }
                else
                {
                    user.OracleCompanyName = await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Oid == request.CompanyOid).Select(d => d.Name).FirstOrDefaultAsync();
                }
            }
            else
                user.OracleCompanyName = null;

            if (!string.IsNullOrEmpty(request.SuperiorLevel1UserName))
            {
                var superiorLevel1 = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.SuperiorLevel1, request.SuperiorLevel1UserName,
                                    request.SuperiorLevel1DisplayName, request.SuperiorLevel1Email, request.SuperiorLevel1FirstName, request.SuperiorLevel1LastName);
                user.SuperiorLevel1 = superiorLevel1.Id;

                //add default role and enterprise
                if (user.SuperiorLevel1.HasValue)
                {
                    var isInRoleViewer = await _userManager.IsInRoleAsync(user.SuperiorLevel1.Value, Constant.UserRole.UAUCViewer);
                    if (!isInRoleViewer)
                    {
                        await UserHelper.AddUserRole(unitOfWork, user.SuperiorLevel1.Value, Constant.UserRole.UAUCViewer);
                    }
                    if (request.OpuIds != null)
                    {
                        var roleQuery = unitOfWork.RoleRepository.GetQuery();
                        var roleGroupPropertyQuery = unitOfWork.MDRoleGroupPropertyRepository
                            .GetQuery();
                        var roleGroupPropertyUserMappingQuery = unitOfWork.RoleGroupPropertyUserMappingRepository
                                .GetQuery();
                        var mdEnterpriseQuery = unitOfWork.MDEnterpriseRepository.GetQuery();

                        foreach (var opuId in request.OpuIds)
                        {
                            await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.SuperiorLevel1.Value, opuId);
                            await UserHelper.CustomAddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCViewer, user.SuperiorLevel1.Value, opuId, roleQuery, roleGroupPropertyQuery, roleGroupPropertyUserMappingQuery, mdEnterpriseQuery);
                        }
                        await unitOfWork.SaveChangesAsync();
                    }
                }
            }
            else
            {
                user.SuperiorLevel1 = request.SuperiorLevel1;
            }


            await unitOfWork.UserRepository.UpdateAsync(user);

            UpdateMdEnterpriseUserMapping(request, user);
            await unitOfWork.SaveChangesAsync();
            //unitOfWork.SaveChangesWithoutDetail();
            return AppResult<bool>.Ok(true);
        }

        private async Task UpdateRoles(ApplicationUser entity, CreateUpdateUserCommand request)
        {
            var lstOldRoleNames = await unitOfWork.RoleRepository.GetQuery()
                .Where(m => m.Users.Any(u => u.UserId == entity.Id))
                .Select(m => m.Name)
                .ToListAsync();

            var lstNewRoleNames = await unitOfWork.RoleRepository.GetQuery()
                .Where(d => request.UserRoles.Contains(d.Id))
                .Select(d => d.Name)
                .ToListAsync();

            var lstAddRoles = lstNewRoleNames.Except(lstOldRoleNames).ToList();
            var lstDeleteRoles = lstOldRoleNames.Except(lstNewRoleNames).ToArray();

            //if (request.IsSystemAdmin)
            //{
            //    lstAddRoles.Add(Constant.UserRole.SystemAdministrator);
            //}
            //else
            //{
            //    if (lstAddRoles.Contains(Constant.UserRole.SystemAdministrator))
            //    {
            //        lstAddRoles.Remove(Constant.UserRole.SystemAdministrator);
            //    }
            //}

            await RemoveExistingRole(entity, lstDeleteRoles);
            await AddNewRole(entity, lstAddRoles.ToArray());

            //to make sure add role group property for user
            if (request.OpuIds != null)
            {
                var listParentIds = unitOfWork.MDEnterpriseRepository
                                      .GetQuery()
                                      .Where(c => c.EnterpriseParentId.HasValue)
                                      .Select(c => c.EnterpriseParentId.Value).ToList();

                var childOpuIds = request.OpuIds.Except(listParentIds).ToList();

                AddRoleGroupPropertyForUser(request.UserRoles, childOpuIds, entity.Id);

                if (lstDeleteRoles != null && lstDeleteRoles.Any())
                {
                    var lstDeleteRolesId = unitOfWork.RoleRepository.GetQuery()
                        .Where(r => lstDeleteRoles.Contains(r.Name)).Select(r => r.Id).ToList();

                    RemoveRoleGroupPropertyForUser(lstDeleteRolesId, childOpuIds, entity.Id);
                }
                //foreach (var roleName in lstNewRoleNames.ToArray())
                //{
                //    foreach (var opuId in childOpuIds)
                //    {
                //        await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, roleName,
                //        entity.Id, opuId);
                //    }
                //}
            }

        }

        private async Task RemoveExistingRole(ApplicationUser user, string[] newRolesName)
        {
            if (newRolesName != null && newRolesName.Length > 0)
            {
                await unitOfWork.UserRepository.RemoveRolesFromUser(user.Id, newRolesName);
            }
        }

        private async Task AddNewRole(ApplicationUser user, string[] newRolesName)
        {
            if (newRolesName != null && newRolesName.Length > 0)
            {
                await unitOfWork.UserRepository.AddRolesToUser(user.Id, newRolesName);
            }
        }

        private string TryAddDomainToUserName(string userName, Guid? credentialSourceId)
        {
            if (string.IsNullOrEmpty(userName)) return userName;

            if (credentialSourceId != null && !userName.Contains("\\"))
            {
                string domainName = unitOfWork.CredentialSourceRepository.GetQuery(d => d.Id == credentialSourceId.Value)
                    .Select(d => d.DomainName)
                    .FirstOrDefault();
                if (!string.IsNullOrEmpty(domainName))
                {
                    domainName = domainName.ToUpper();
                    string userNameTemp = userName.ToUpper();
                    if (!userNameTemp.Contains(domainName + "\\"))
                    {
                        userName = domainName + "\\" + userName;
                    }
                }
            }

            return userName;
        }

        private (string UserName, Guid? CredentialSourceId) TryAddDomainToUserName(string userName, string credentialSource)
        {
            var credentialSourceId = new Nullable<Guid>();

            if (string.IsNullOrEmpty(userName)) return (userName, null);

            if (!string.IsNullOrEmpty(credentialSource) && !userName.Contains("\\"))
            {
                var credentialSourceInfo = GetCredentialSource(credentialSource);

                string userNameTemp = userName.ToUpper();

                if (credentialSourceInfo != null && credentialSourceInfo != null && !userNameTemp.Contains(credentialSourceInfo.CredentialSourceName + "\\"))
                {
                    userName = credentialSourceInfo.CredentialSourceName + "\\" + userName;
                    credentialSourceId = credentialSourceInfo.CredentialSourceId;
                }
                else if (!userNameTemp.Contains(credentialSource + "\\"))

                {
                    userName = credentialSource + "\\" + userName;

                }
            }

            return (userName, credentialSourceId);
        }

        public CredentialSourceModel GetCredentialSource(string credentialSource)
        {
            Guid credentialSourceId;
            var credentialSourceIdTemp = Guid.TryParse(credentialSource, out credentialSourceId);

            var result = new CredentialSourceModel();

            if (credentialSourceIdTemp)
            {
                var creInfo = unitOfWork.CredentialSourceRepository.GetQuery(d => d.Id == credentialSourceId)
                   .Select(d => new { d.DomainName, d.Id })
                   .FirstOrDefault();

                result.CredentialSourceName = creInfo.DomainName;
                result.CredentialSourceId = creInfo.Id;
            }
            else if (!string.IsNullOrEmpty(credentialSource))
            {
                var creInfo = unitOfWork.CredentialSourceRepository.GetQuery(d => d.DomainName == credentialSource)
                   .Select(d => new { d.DomainName, d.Id })
                   .FirstOrDefault();

                result.CredentialSourceName = creInfo.DomainName;
                result.CredentialSourceId = creInfo.Id;
            }

            return result;
        }

        private void AddRoleGroupPropertyForUser(List<Guid> lstRoleIds, List<Guid> lstOpuIds, Guid userId)
        {
            var lstExistedRoleGroups = unitOfWork.MDRoleGroupPropertyRepository.GetQuery(t =>
                    lstRoleIds.Contains(t.RoleId) && t.MDEnterpriseId.HasValue &&
                    lstOpuIds.Contains(t.MDEnterpriseId.Value))
                //    .Select(t => new
                //{
                //    t.Id, t.MDEnterpriseId, t.RoleId
                //})
                .ToList();

            var lstRoles = unitOfWork.RoleRepository.GetQuery(t => lstRoleIds.Contains(t.Id)).Select(t => new
            {
                t.Id,
                t.Name
            }).ToList();

            var lstOpus = unitOfWork.MDEnterpriseRepository.GetQuery(t => lstOpuIds.Contains(t.Id)).Select(t => new
            {
                t.Id,
                t.Name
            }).ToList();

            var lstExistedRoleGroupUserMapping = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(t =>
                t.UserId == userId && lstRoleIds.Contains(t.RoleGroupProperty.RoleId) &&
                t.RoleGroupProperty.MDEnterpriseId.HasValue &&
                lstOpuIds.Contains(t.RoleGroupProperty.MDEnterpriseId.Value)).Select(t => new
                {
                    t.RoleGroupProperty.RoleId,
                    t.UserId,
                    t.RoleGroupProperty.MDEnterpriseId
                }).ToList();

            foreach (var role in lstRoles)
            {
                foreach (var opu in lstOpus)
                {
                    if (!lstExistedRoleGroupUserMapping.Any(t => t.RoleId == role.Id && t.MDEnterpriseId == opu.Id))
                    {
                        var roleGroupProperty =
                            lstExistedRoleGroups.FirstOrDefault(t => t.RoleId == role.Id && t.MDEnterpriseId == opu.Id);
                        if (roleGroupProperty == null)
                        {
                            roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                            {
                                Id = Guid.NewGuid(),
                                Name = opu.Name + "_" + role.Name,
                                Description = opu.Name + "_" + role.Name,
                                RoleId = role.Id,
                                MDEnterpriseId = opu.Id,
                                //RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                                IsActive = true,
                                InsertedById = _signInManager.CurrentUserId,
                                UpdatedById = _signInManager.CurrentUserId,
                                InsertedAt = DateTime.Now,
                                UpdatedAt = DateTime.Now,
                            };
                            unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroupProperty);
                        }

                        var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                        {
                            UserId = userId,
                            RoleGroupPropertyId = roleGroupProperty.Id,
                            IsActive = true,
                            InsertedById = _signInManager.CurrentUserId,
                            UpdatedById = _signInManager.CurrentUserId,
                            InsertedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                        };
                        unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entity);
                    }
                }
            }
        }

        private void RemoveRoleGroupPropertyForUser(List<Guid> lstRoleIds, List<Guid> lstOpuIds, Guid userId)
        {
            var lstRoles = unitOfWork.RoleRepository.GetQuery(t => lstRoleIds.Contains(t.Id)).Select(t => new
            {
                t.Id,
                t.Name
            }).ToList();

            var lstOpus = unitOfWork.MDEnterpriseRepository.GetQuery(t => lstOpuIds.Contains(t.Id)).Select(t => new
            {
                t.Id,
                t.Name
            }).ToList();

            var roleGroupPropertyMappingQuery = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery();

            var lstExistedRoleGroupUserMapping = roleGroupPropertyMappingQuery.Where(t =>
                t.UserId == userId && lstRoleIds.Contains(t.RoleGroupProperty.RoleId) &&
                t.RoleGroupProperty.MDEnterpriseId.HasValue &&
                lstOpuIds.Contains(t.RoleGroupProperty.MDEnterpriseId.Value)).Select(t => new
                {
                    t.RoleGroupProperty.RoleId,
                    t.UserId,
                    t.RoleGroupProperty.MDEnterpriseId
                }).ToList();

            foreach (var role in lstRoles)
            {
                foreach (var opu in lstOpus)
                {
                    if (lstExistedRoleGroupUserMapping.Any(t => t.RoleId == role.Id && t.UserId == userId && t.MDEnterpriseId == opu.Id))
                    {
                        var lstRoleGroupPropertyMapping =
                            roleGroupPropertyMappingQuery.Where(t => t.RoleGroupProperty.RoleId == role.Id && t.UserId == userId && t.RoleGroupProperty.MDEnterpriseId == opu.Id)
                            .ToList();
                        foreach (var roleGroupPropertyMapping in lstRoleGroupPropertyMapping)
                        {
                            unitOfWork.RoleGroupPropertyUserMappingRepository.Delete(roleGroupPropertyMapping);
                        }
                    }
                }
            }

        }
    }
}

public class CredentialSourceModel
{
    public string CredentialSourceName { get; set; }
    public Guid CredentialSourceId { get; set; }
}
