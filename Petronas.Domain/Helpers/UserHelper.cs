using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public static class UserHelper
    {
        public static bool IsUserHasAdminRole(IApplicationSignInManager signInManager)
        {
            var listAdminRoles = new[]
            {
                Constant.UserRole.SystemAdministrator
            };

            return signInManager.CurrentUser.ListUserRoles.Intersect(listAdminRoles).Any();
        }

        public static async Task<string> GetAllUserDisplayNamesInList(IPetronasUnitOfWork unitOfWork,
            List<Guid> userIds)
        {
            var allUserFullNames = await unitOfWork.UserRepository.GetQuery()
                .Where(t => userIds.Contains(t.Id))
                .Select(t => t.DisplayName)
                .ToListAsync();

            string receiverNames = string.Join(", ", allUserFullNames);

            return receiverNames;
        }

        public static async Task<string> GetUserDisplayNameByIdAsync(IPetronasUnitOfWork unitOfWork, Guid userId)
        {
            var userFullName = await unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .Select(t => t.DisplayName)
                .FirstOrDefaultAsync();

            return userFullName;
        }

        public static string GetUserDisplayNameById(IPetronasUnitOfWork unitOfWork, Guid userId)
        {
            var userFullName = unitOfWork.UserRepository.GetQuery()
                .Where(t => t.Id == userId)
                .Select(t => t.DisplayName)
                .FirstOrDefault();

            return userFullName;
        }

        public static async Task<UserInformationViewModel> GetOrCreateUserAd(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager, Guid? userId, string userName,
            string displayName, string email, string firstName, string lastName)
        {
            Guid? credentialSourceId = null;
            string credentialSourceName = null;

            if (!string.IsNullOrEmpty(userName) && userName.Contains(@"\"))
            {
                var users = userName.Split(@"\".ToCharArray(), System.StringSplitOptions.RemoveEmptyEntries);
                if (users.Count() > 1 && users.Count() == 2)
                {
                    credentialSourceName = users[0].ToUpper();
                }
            }

            if (!string.IsNullOrEmpty(credentialSourceName))
            {
                var credentialSource = unitOfWork.CredentialSourceRepository
                    .GetQuery()
                    .FirstOrDefault(c => c.DomainName.ToUpper().Equals(credentialSourceName));
                if (credentialSource != null)
                {
                    credentialSourceId = credentialSource.Id;
                }
            }

            //check existing user
            var userQuery = unitOfWork.UserRepository.GetQuery().Select(x => new UserInformationViewModel
            {
                Id = x.Id,
                UserName = x.UserName,
                Email = x.Email,
                CredentialSourceId = x.CredentialSourceId
            });

            if (userId != Guid.Empty)
            {
                userQuery = userQuery.Where(x => x.Id == userId);

                var entityUser = await userQuery.FirstOrDefaultAsync();
                if (entityUser != null) return entityUser;
            }
            else
            {
                var entityUser = new UserInformationViewModel();
                userQuery = userQuery.Where(x => x.Email == email);

                if (userQuery.Count() > 1)
                {
                    var entityUserCredential = userQuery.FirstOrDefault(x => x.CredentialSourceId != null);
                    if (entityUserCredential != null)
                    {
                        entityUser = entityUserCredential;
                    }
                    else
                    {
                        entityUser = await userQuery.FirstOrDefaultAsync();
                    }
                }
                else
                {
                    entityUser = await userQuery.FirstOrDefaultAsync();
                }

                if (entityUser != null)
                {
                    if (credentialSourceId != null && entityUser.CredentialSourceId == null)
                    {
                        var userEntity = await unitOfWork.UserRepository.GetQuery().Where(c => c.UserName == userName)
                            .FirstOrDefaultAsync();
                        if (userEntity != null)
                        {
                            userEntity.CredentialSourceId = credentialSourceId;
                            unitOfWork.UserRepository.UpdateWithoutLog(userEntity);
                            await unitOfWork.SaveChangesAsync();
                        }
                    }

                    return entityUser;
                }
            }


            //create user
            var currentDateTime = DateTime.Now;
            var currentUser = signInManager.CurrentUser;



            var entity = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                FirstName = firstName,
                LastName = lastName,
                DisplayName = displayName,
                Email = email,
                IsActive = true,
                IsDeleted = false,
                InsertedAt = currentDateTime,
                InsertedById = currentUser != null ? currentUser.Id : Guid.Empty,
                UpdatedAt = currentDateTime,
                UpdatedById = currentUser != null ? currentUser.Id : Guid.Empty,
                CredentialSourceId = credentialSourceId,
                Pin = Constant.DefaultPin,
            };

            unitOfWork.UserRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();
            return new UserInformationViewModel
            {
                Id = entity.Id,
                UserName = entity.UserName
            };
        }

        public static async Task AddUserRole(IPetronasUnitOfWork unitOfWork, Guid userId, string roleName,
            bool isSyncFromUhse = false)
        {
            var user = await unitOfWork.UserRepository
                .GetByIdAsync(userId);


            var role = await unitOfWork.RoleRepository
                .GetQuery()
                .Where(c => c.Name == roleName)
                .FirstOrDefaultAsync();


            if (user != null && role != null)
            {
                var isUserinRole = user.Roles.Any(c => c.RoleId == role.Id);
                if (!isUserinRole)
                {
                    var userrole = new ApplicationUserRole()
                    {
                        UserId = user.Id,
                        RoleId = role.Id
                    };
                    user.Roles.Add(userrole);

                    if (isSyncFromUhse)
                    {
                        unitOfWork.UserRepository.UpdateWithoutLog(user);
                    }
                    else
                    {
                        unitOfWork.UserRepository.Update(user);
                    }
                }
            }
        }

        public static async Task AddUserRole(IPetronasUnitOfWork unitOfWork, Guid userId, Guid roleId)
        {
            var user = await unitOfWork.UserRepository
                .GetByIdAsync(userId);

            if (user != null)
            {
                var isUserinRole = user.Roles.Any(c => c.RoleId == roleId);
                if (!isUserinRole)
                {
                    var userRole = new ApplicationUserRole()
                    {
                        UserId = user.Id,
                        RoleId = roleId
                    };
                    user.Roles.Add(userRole);
                    unitOfWork.UserRepository.UpdateWithoutLog(user);
                }
            }
        }

        public static void AddUserRoleForImportLocation(IPetronasUnitOfWork unitOfWork, ApplicationUser user,
            Guid roleId)
        {

            var userrole = new ApplicationUserRole()
            {
                UserId = user.Id,
                RoleId = roleId
            };
            user.Roles.Add(userrole);
            unitOfWork.UserRepository.UpdateWithoutLog(user);
        }

        public static async Task AddEnterpriseUserMapping(IPetronasUnitOfWork unitOfWork, Guid userId, Guid mdEnterpriseId)
        {
            var isExits = await unitOfWork.MDEnterpriseUserMappingRepository
                .GetQuery()
                .AnyAsync(x => x.UserId == userId && x.MDEnterpriseId == mdEnterpriseId);

            if (!isExits)
            {
                var entity = new MDEnterpriseUserMapping()
                {
                    UserId = userId,
                    MDEnterpriseId = mdEnterpriseId,
                    IsActive = true,
                };
                unitOfWork.MDEnterpriseUserMappingRepository.Add(entity);
            }
        }

        public static async Task AddRoleGroupPropertyUserMapping(IPetronasUnitOfWork unitOfWork, string roleName,
            Guid userId, Guid mdEnterpriseId, bool isSyncFromUhse = false)
        {
            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == roleName);
            if (role != null)
            {
                await AddRoleGroupPropertyUserMapping(unitOfWork, role, userId, mdEnterpriseId, isSyncFromUhse);
            }
        }

        public static async Task AddRoleGroupPropertyUserMapping(IPetronasUnitOfWork unitOfWork, ApplicationRole role, Guid userId, Guid mdEnterpriseId,
            bool isSyncFromUhse = false)
        {
            var mdRoleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository
                .GetQuery()
                .FirstOrDefaultAsync(x =>
                    x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == null);

            Guid mdRoleGroupPropertyId;

            if (mdRoleGroupProperty != null)
            {
                mdRoleGroupPropertyId = mdRoleGroupProperty.Id;
            }
            else
            {
                var userRole = role.MDRoleGroupProperties.FirstOrDefault(x => x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == null);
                // Check exist in MDRoleGroupProperties added list
                if (userRole == null)
                {
                    var prefix = await unitOfWork.MDEnterpriseRepository.GetQuery()
                        .Where(x => x.Id == mdEnterpriseId)
                        .Select(x => x.Name).FirstOrDefaultAsync();

                    mdRoleGroupPropertyId = Guid.NewGuid();
                    var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = mdRoleGroupPropertyId,
                        Name = prefix + "_" + role.Name,
                        Description = prefix + "_" + role.Name,
                        RoleId = role.Id,
                        MDEnterpriseId = mdEnterpriseId,
                        RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                }
                else
                {
                    mdRoleGroupPropertyId = userRole.RoleId;
                }
            }

            var roleGroupPropertyUserMappingExist = await unitOfWork.RoleGroupPropertyUserMappingRepository
                .GetQuery()
                .AnyAsync(x => x.UserId == userId && x.RoleGroupPropertyId == mdRoleGroupPropertyId);
            if (!roleGroupPropertyUserMappingExist)
            {
                var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                {
                    UserId = userId,
                    RoleGroupPropertyId = mdRoleGroupPropertyId,
                    IsActive = true,
                };
                if (isSyncFromUhse)
                {
                    unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entity);
                }
                else
                {
                    unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);
                }
            }
        }

        public static async Task AddRoleGroupPropertyUserMappingLocation(IPetronasUnitOfWork unitOfWork,
            ApplicationRole role,
            Guid userId, Guid mdEnterpriseId, bool isSyncFromUhse = false, Guid? locationId = null)
        {
            var mdRoleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository
                    .GetQuery()
                    .FirstOrDefaultAsync(x =>
                        x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == locationId);

            if (mdRoleGroupProperty == null)
            {
                var opuName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                         .Where(x => x.Id == mdEnterpriseId)
                         .Select(x => x.Name).FirstOrDefaultAsync();

                var locationName = await unitOfWork.MDLocationRepository.GetQuery()
                   .Where(x => x.Id == locationId)
                   .Select(x => x.Name).FirstOrDefaultAsync();

                var roleGroup = new Model.Entities.MDRoleGroupProperty
                {
                    Id = Guid.NewGuid(),
                    Description = $"{opuName}_{locationName}_{role.Name}",
                    MDLocationId = locationId,
                    Name = $"{opuName}_{locationName}_{role.Name}",
                    IsActive = true,
                    MDEnterpriseId = mdEnterpriseId,
                    RoleId = role.Id,
                };
                unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroup);

                var userRoleGroup = new RoleGroupPropertyUserMapping
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    IsActive = true,
                    RoleGroupPropertyId = roleGroup.Id
                };
                unitOfWork.RoleGroupPropertyUserMappingRepository.Add(userRoleGroup);

            }
            else
            {
                var roleGroupPropertyUserMappingExist = await unitOfWork.RoleGroupPropertyUserMappingRepository
                                                          .GetQuery()
                                                          .AnyAsync(x => x.UserId == userId && x.RoleGroupPropertyId == mdRoleGroupProperty.Id
                                                                        && x.RoleGroupProperty.RoleId == role.Id);

                if (!roleGroupPropertyUserMappingExist)
                {
                    var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                    {
                        UserId = userId,
                        RoleGroupPropertyId = mdRoleGroupProperty.Id,
                        IsActive = true,
                    };
                    if (isSyncFromUhse)
                    {
                        unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entity);
                    }
                    else
                    {
                        unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);
                    }
                }
            }
        }
        public static async Task AddRoleGroupPropertyUserMappingLocation(IPetronasUnitOfWork unitOfWork, string roleName,
           Guid userId, Guid mdEnterpriseId, bool isSyncFromUhse = false, Guid? locationId = null)
        {
            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == roleName);
            if (role != null)
            {
                await AddRoleGroupPropertyUserMappingLocation(unitOfWork, role, userId, mdEnterpriseId, isSyncFromUhse,
                    locationId);
            }
        }

        // Custom Add Role Group Property User Mapping
        public static async Task CustomAddRoleGroupPropertyUserMapping(IPetronasUnitOfWork unitOfWork, string roleName,
            Guid userId, Guid mdEnterpriseId, IQueryable<ApplicationRole> roleQuery, IQueryable<MDRoleGroupProperty> roleGroupPropertyQuery,
            IQueryable<RoleGroupPropertyUserMapping> roleGroupPropertyUserMappingQuery,
            IQueryable<MDEnterprise> mdEnterpriseQury, bool isSyncFromUhse = false)
        {
            var role = roleQuery.FirstOrDefault(x => x.Name == roleName);
            if (role != null)
            {
                var mdRoleGroupProperty = roleGroupPropertyQuery
                    .FirstOrDefault(x =>
                        x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == null);

                Guid mdRoleGroupPropertyId;

                if (mdRoleGroupProperty != null)
                {
                    mdRoleGroupPropertyId = mdRoleGroupProperty.Id;
                }
                else
                {
                    var userRole = roleGroupPropertyQuery.FirstOrDefault(x => x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == null);
                    // Check exist in MDRoleGroupProperties added list
                    if (userRole == null)
                    {
                        var prefix = mdEnterpriseQury
                             .Where(x => x.Id == mdEnterpriseId)
                             .Select(x => x.Name).FirstOrDefault();

                        mdRoleGroupPropertyId = Guid.NewGuid();
                        var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                        {
                            Id = mdRoleGroupPropertyId,
                            Name = prefix + "_" + role.Name,
                            Description = prefix + "_" + role.Name,
                            RoleId = role.Id,
                            MDEnterpriseId = mdEnterpriseId,
                            RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                            IsActive = true,
                        };

                        role.MDRoleGroupProperties.Add(roleGroupProperty);
                    }
                    else
                    {
                        mdRoleGroupPropertyId = userRole.RoleId;
                    }
                }

                var roleGroupPropertyUserMappingExist = roleGroupPropertyUserMappingQuery
                    .Any(x => x.UserId == userId && x.RoleGroupPropertyId == mdRoleGroupPropertyId);
                if (!roleGroupPropertyUserMappingExist)
                {
                    var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                    {
                        UserId = userId,
                        RoleGroupPropertyId = mdRoleGroupPropertyId,
                        IsActive = true,
                    };
                    if (isSyncFromUhse)
                    {
                        unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entity);
                    }
                    else
                    {
                        unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);
                    }
                }

            }
        }

        public static async Task AddRoleGroupPropertyUserMappingLocation(IPetronasUnitOfWork unitOfWork, string roleName, Guid userId, Guid mdEnterpriseId, Guid locationId, bool isSyncFromUhse = false)
        {
            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == roleName);
            if (role != null)
            {
                var mdRoleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == locationId);

                Guid mdRoleGroupPropertyId;

                if (mdRoleGroupProperty != null)
                {
                    mdRoleGroupPropertyId = mdRoleGroupProperty.Id;
                }
                else
                {
                    var enterpriseName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                        .Where(x => x.Id == mdEnterpriseId)
                        .Select(x => x.Name).FirstOrDefaultAsync();

                    var locationName = await unitOfWork.MDLocationRepository.GetQuery()
                        .Where(x => x.Id == locationId)
                        .Select(x => x.Name).FirstOrDefaultAsync();
                    mdRoleGroupPropertyId = Guid.NewGuid();

                    var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = mdRoleGroupPropertyId,
                        Name = enterpriseName + "_" + locationName + "_" + role.Name,
                        Description = enterpriseName + "_" + locationName + "_" + role.Name,
                        RoleId = role.Id,
                        MDEnterpriseId = mdEnterpriseId,
                        MDLocationId = locationId,
                        RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                }

                var roleGroupPropertyUserMapping = await unitOfWork.RoleGroupPropertyUserMappingRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.RoleGroupPropertyId == mdRoleGroupPropertyId);

                if (roleGroupPropertyUserMapping == null)
                {
                    var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                    {
                        UserId = userId,
                        RoleGroupPropertyId = mdRoleGroupPropertyId,
                        IsActive = true,
                    };

                    if (isSyncFromUhse)
                    {
                        unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entity);
                    }
                    else
                    {
                        unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);
                    }
                }
            }
        }

        public static async Task AddRoleGroupPropertyLocationOnlyTrigger(IPetronasUnitOfWork unitOfWork, string roleName
                                                                            , Guid mdEnterpriseId, Guid locationId, string locationName)
        {
            var enterpriseName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                          .Where(x => x.Id == mdEnterpriseId)
                          .Select(x => x.Name).FirstOrDefaultAsync();

            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == roleName);
            if (role != null)
            {
                var mdRoleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == locationId);

                if (mdRoleGroupProperty == null)
                {
                    var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = Guid.NewGuid(),
                        Name = enterpriseName + "_" + locationName + "_" + role.Name,
                        Description = enterpriseName + "_" + locationName + "_" + role.Name,
                        RoleId = role.Id,
                        MDEnterpriseId = mdEnterpriseId,
                        MDLocationId = locationId,
                        RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                    unitOfWork.SaveChanges();
                }
            }
        }
        public static async Task AddRoleGroupPropertyUserMappingLocationOnlyTrigger(IPetronasUnitOfWork unitOfWork, string roleName
                                                                                    , Guid userId, Guid mdEnterpriseId
                                                                                    , Guid locationId, string locationName)
        {
            var enterpriseName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                          .Where(x => x.Id == mdEnterpriseId)
                          .Select(x => x.Name).FirstOrDefaultAsync();

            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == roleName);
            if (role != null)
            {
                var mdRoleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == locationId);


                var roleGroupPropertyUserMapping = await unitOfWork.RoleGroupPropertyUserMappingRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.RoleGroupPropertyId == mdRoleGroupProperty.Id);

                if (roleGroupPropertyUserMapping == null)
                {
                    var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                    {
                        UserId = userId,
                        RoleGroupPropertyId = mdRoleGroupProperty.Id,
                        IsActive = true,
                    };

                    unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entity);
                }
            }
        }

        public static async Task<Guid> AddRoleGroupPropertyUserMappingLocationOnlyImport(IPetronasUnitOfWork unitOfWork, string roleName, Guid userId, Guid mdEnterpriseId, Guid locationId, string locationName)
        {
            var enterpriseName = await unitOfWork.MDEnterpriseRepository.GetQuery()
                          .Where(x => x.Id == mdEnterpriseId)
                          .Select(x => x.Name).FirstOrDefaultAsync();

            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Name == roleName);
            if (role != null)
            {
                var mdRoleGroupProperty = await unitOfWork.MDRoleGroupPropertyRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.RoleId == role.Id && x.MDEnterpriseId == mdEnterpriseId && x.MDLocationId == locationId);

                Guid mdRoleGroupPropertyId;

                if (mdRoleGroupProperty != null)
                {
                    mdRoleGroupPropertyId = mdRoleGroupProperty.Id;
                }
                else
                {
                    mdRoleGroupPropertyId = Guid.NewGuid();
                    var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = mdRoleGroupPropertyId,
                        Name = enterpriseName + "_" + locationName + "_" + role.Name,
                        Description = enterpriseName + "_" + locationName + "_" + role.Name,
                        RoleId = role.Id,
                        MDEnterpriseId = mdEnterpriseId,
                        MDLocationId = locationId,
                        RoleGroupPropertyUserMappings = new List<RoleGroupPropertyUserMapping>(),
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                }

                var roleGroupPropertyUserMapping = await unitOfWork.RoleGroupPropertyUserMappingRepository
                .GetQuery()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.RoleGroupPropertyId == mdRoleGroupPropertyId);

                if (roleGroupPropertyUserMapping == null)
                {
                    var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                    {
                        UserId = userId,
                        RoleGroupPropertyId = mdRoleGroupPropertyId,
                        IsActive = true,
                    };
                    unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);
                }
                return mdRoleGroupPropertyId;
            }
            return Guid.Empty;
        }

        public static async Task AddRoleGroupPropertyUserMappingLocationHasRGPOnlyImport(IPetronasUnitOfWork unitOfWork, Guid userId, Guid mdRoleGroupPropertyId)
        {
            if (mdRoleGroupPropertyId != Guid.Empty)
            {
                var entity = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                {
                    UserId = userId,
                    RoleGroupPropertyId = mdRoleGroupPropertyId,
                    IsActive = true,
                };
                unitOfWork.RoleGroupPropertyUserMappingRepository.Add(entity);
            }

        }

        public static string UserNameWithoutDomain(string userName)
        {
            if (userName != null && userName.Contains(@"\"))
            {
                var users = userName.Split(@"\".ToCharArray(), System.StringSplitOptions.RemoveEmptyEntries);
                if (users.Count() > 1 && users.Count() == 2)
                {
                    userName = users[1];
                }
            }

            return userName;
        }

        public static bool CheckRoleGroupProperty(IPetronasUnitOfWork unitOfWork, string roleName, Guid userId, Guid mdEnterpriseId)
        {
            var roleGroupProperty = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                .Where(t => t.Role.Name == roleName && t.MDEnterpriseId == mdEnterpriseId).FirstOrDefault();
            if (roleGroupProperty != null)
            {
                var checkUserMappingRole = roleGroupProperty.RoleGroupPropertyUserMappings
                    .Where(a => a.UserId == userId && roleGroupProperty.Id == a.RoleGroupPropertyId);
                if (checkUserMappingRole != null)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CheckUserInRoleByRoleId(IPetronasUnitOfWork unitOfWork, Guid roleId, Guid userId)
        {
            var user = unitOfWork.UserRepository.GetQuery(true)
                .Where(t => t.Id == userId).FirstOrDefault();

            var role = unitOfWork.RoleRepository
              .GetQuery()
              .Where(c => c.Id == roleId)
              .FirstOrDefault();

            if (user != null && role != null)
            {
                var roles = user.Roles.Select(c => c.Role);
                if (roles.Contains(role))
                {
                    return true;
                }
            }
            return false;
        }

        public static string RemoveCredentialSource(string userName)
        {
            var user = userName;
            if (!string.IsNullOrWhiteSpace(userName))
            {
                var users = userName.Split(@"\".ToCharArray(), System.StringSplitOptions.RemoveEmptyEntries);
                if (users.Count() > 1)
                {
                    user = users[1];
                    for (int i = 2; i < users.Length; i++)
                    {
                        user = string.Format(@"{0}\{1}", user, users[i]);
                    }
                }
            }
            return user;
        }

        public static string InitMd5(string text)
        {
            // Use input string to calculate MD5 hash
            using (var md5 = MD5.Create())
            {
                var inputBytes = Encoding.ASCII.GetBytes(text);
                var hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to hexadecimal string
                var sb = new StringBuilder();
                for (var i = 0; i < hashBytes.Length; i++)
                    sb.Append(hashBytes[i].ToString("X2"));
                return sb.ToString();
            }
        }

        public static string HashPasswordDefaultUser(string password)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(password);
            byte[] inArray = HashAlgorithm.Create("SHA1").ComputeHash(bytes);
            return Convert.ToBase64String(inArray);
        }

        public static string UserNameWithoutEmail(string userName)
        {
            if (userName.Contains("@"))
            {
                var users = userName.Split("@".ToCharArray(), System.StringSplitOptions.RemoveEmptyEntries);
                if (users.Count() > 1)
                {
                    userName = users[0];
                }
            }

            return userName;
        }

        public static async Task AssignUser(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, Guid? userId, string roleName, Guid opuId)
        {
            if (!userId.HasValue) return;

            if (!await userManager.IsInRoleAsync(userId.Value, roleName))
            {
                await AddUserRole(unitOfWork, userId.Value, roleName);
            }

            await AddEnterpriseUserMapping(unitOfWork, userId.Value, opuId);
            await AddRoleGroupPropertyUserMapping(unitOfWork, roleName, userId.Value, opuId);
        }
    }
}
