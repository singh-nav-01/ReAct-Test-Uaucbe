using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class TriggerDuplicateUsersHandler : BaseHandler, ICommandHandler<TriggerDuplicateUsersCommand, int>
    {
        private readonly IApplicationSignInManager _signInManager;
        public TriggerDuplicateUsersHandler(IPetronasUnitOfWork uniOfWork, IApplicationSignInManager signInManager) :
       base(uniOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<int> ExecuteAsync(TriggerDuplicateUsersCommand request)
        {
            if (request.isStaff)
            {
                var usernameDuplicate = unitOfWork.UserRepository.GetQuery(true)
                 .Where(x => x.IsDeleted == false)
                 .GroupBy(x => x.UserName)
                 .Where(p => p.Count() > 1).Select(x => x.Key);
                var staffDuplicate = unitOfWork.UserRepository.GetQuery(true)
                   .OrderBy(x => x.Email)
                   .Where(x => usernameDuplicate.Contains(x.UserName) && x.UserName.Contains("\\") && !x.UserName.Contains("@")).ToList();
                var result = await UpdatestaffDuplicationAsync(staffDuplicate);

                unitOfWork.SaveChanges();
                return result;
            }
            else
            {
                var emailUsersDuplicate = unitOfWork.UserRepository.GetQuery(true)
                 .Where(x => x.IsDeleted == false)
                 .GroupBy(x => x.Email)
                 .Where(p => p.Count() > 1).Select(x => x.Key);
                var contractorsDuplicate = unitOfWork.UserRepository.GetQuery(true)
                   .OrderBy(x => x.Email)
                   .Where(x => emailUsersDuplicate.Contains(x.Email) && !x.UserName.Contains("\\") && !x.UserName.Contains("@")).ToList();

                var result = await UpdateContractorDuplicationAsync(contractorsDuplicate);

                unitOfWork.SaveChanges();
                return result;
            }



        }

        public async Task<int> UpdateContractorDuplicationAsync(List<ApplicationUser> users)
        {
            int i = 0;
            foreach (var item in users)
            {
                var mdids = item.MDEnterpriseUserMappings.Select(c => c.MDEnterpriseId);

                var userhasdomains = unitOfWork.UserRepository.GetQuery(true)
               .OrderBy(x => x.Email)
               .Where(x => x.Email == item.Email && x.UserName.Contains("\\")).ToList();

                foreach (var us in userhasdomains)
                {
                    var opuids = us.MDEnterpriseUserMappings.Select(c => c.MDEnterpriseId);
                    us.SuperiorLevel1 = item.SuperiorLevel1;

                    var oupidupdate = mdids.Except(opuids);
                    if (oupidupdate.Any())
                    {

                        foreach (var md in oupidupdate)
                        {
                            //md mapping
                            await UserHelper.AddEnterpriseUserMapping(unitOfWork, us.Id, md);

                            //add role group properties
                            foreach (var role in us.Roles.Select(c => c.Role.Name))
                            {
                                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role, us.Id, md);
                            }
                        }
                    }
                }
                if (userhasdomains.Any())
                {
                    item.IsDeleted = true;
                    i++;
                }
            }
            return i;
        }

        public async Task<int> UpdatestaffDuplicationAsync(List<ApplicationUser> users)
        {
            int i = 0;
            foreach (var user in users)
            {
                if (!user.IsDeleted)
                {
                    var userEnterperiseIds = user.MDEnterpriseUserMappings.Select(c => c.MDEnterpriseId);
                    var duplicateUsers = users.Where(x => x.Email.Equals(user.Email) && x.Id != user.Id && x.IsDeleted == false).ToList();

                    foreach (var duplicateUser in duplicateUsers)
                    {
                        var duplicateUserEnterperiseIds = duplicateUser.MDEnterpriseUserMappings.Select(c => c.MDEnterpriseId);

                        if (user.IsActive && duplicateUser.IsActive) // if both user is Active 
                        {
                            if ((user.LastLoginDate != null && duplicateUser.LastLoginDate == null) ||
                                   (user.LastLoginDate != null && duplicateUser.LastLoginDate != null && user.LastLoginDate > duplicateUser.LastLoginDate) ||
                                   (user.LastLoginDate == null && duplicateUser.LastLoginDate == null && user.InsertedAt > duplicateUser.InsertedAt))
                            {
                                user.SuperiorLevel1 = duplicateUser.SuperiorLevel1;

                                var listReports = unitOfWork.UAUCReportRepository.GetQuery().Where(x => x.InsertedById == duplicateUser.Id).ToList();
                                listReports.ForEach(x => x.InsertedById = user.Id);
                                var wlTaskViewAUthorize = unitOfWork.WorkflowTaskViewAuthorizeRepository.GetQuery().Where(x => x.UserId == duplicateUser.Id).ToList();
                                wlTaskViewAUthorize.ForEach(x => x.UserId = user.Id);

                                var oupIdsUpdated = duplicateUserEnterperiseIds.Except(userEnterperiseIds);
                                if (oupIdsUpdated.Any())
                                {
                                    foreach (var md in oupIdsUpdated)
                                    {
                                        //md mapping
                                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, md);

                                        //add role group properties
                                        foreach (var role in user.Roles.Select(c => c.Role.Name))
                                        {
                                            await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role, user.Id, md);
                                        }
                                    }
                                }
                                duplicateUser.IsActive = false;
                                duplicateUser.IsDeleted = true;
                            }
                            else
                            {
                                duplicateUser.SuperiorLevel1 = user.SuperiorLevel1;

                                var listReports = unitOfWork.UAUCReportRepository.GetQuery().Where(x => x.InsertedById == user.Id).ToList();
                                listReports.ForEach(x => x.InsertedById = duplicateUser.Id);
                                var wlTaskViewAUthorize = unitOfWork.WorkflowTaskViewAuthorizeRepository.GetQuery().Where(x => x.UserId == user.Id).ToList();
                                wlTaskViewAUthorize.ForEach(x => x.UserId = duplicateUser.Id);

                                var oupIdsUpdated = userEnterperiseIds.Except(duplicateUserEnterperiseIds);
                                if (oupIdsUpdated.Any())
                                {
                                    foreach (var md in oupIdsUpdated)
                                    {
                                        //md mapping
                                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, duplicateUser.Id, md);

                                        //add role group properties
                                        foreach (var role in duplicateUser.Roles.Select(c => c.Role.Name))
                                        {
                                            await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role, duplicateUser.Id, md);
                                        }
                                    }
                                }
                                user.IsActive = false;
                                user.IsDeleted = true;
                            }
                        }
                        else
                        {
                            if (user.IsActive && !duplicateUser.IsActive)
                            {
                                user.SuperiorLevel1 = duplicateUser.SuperiorLevel1;

                                var listReports = unitOfWork.UAUCReportRepository.GetQuery().Where(x => x.InsertedById == duplicateUser.Id).ToList();
                                listReports.ForEach(x => x.InsertedById = user.Id);
                                var wlTaskViewAUthorize = unitOfWork.WorkflowTaskViewAuthorizeRepository.GetQuery().Where(x => x.UserId == duplicateUser.Id).ToList();
                                wlTaskViewAUthorize.ForEach(x => x.UserId = user.Id);

                                var oupIdsUpdated = duplicateUserEnterperiseIds.Except(userEnterperiseIds);
                                if (oupIdsUpdated.Any())
                                {
                                    foreach (var md in oupIdsUpdated)
                                    {
                                        //md mapping
                                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, md);

                                        //add role group properties
                                        foreach (var role in user.Roles.Select(c => c.Role.Name))
                                        {
                                            await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role, user.Id, md);
                                        }
                                    }
                                }
                                duplicateUser.IsDeleted = true;
                            }
                            else
                            {
                                duplicateUser.SuperiorLevel1 = user.SuperiorLevel1;

                                var listReports = unitOfWork.UAUCReportRepository.GetQuery().Where(x => x.InsertedById == user.Id).ToList();
                                listReports.ForEach(x => x.InsertedById = duplicateUser.Id);
                                var wlTaskViewAUthorize = unitOfWork.WorkflowTaskViewAuthorizeRepository.GetQuery().Where(x => x.UserId == user.Id).ToList();
                                wlTaskViewAUthorize.ForEach(x => x.UserId = duplicateUser.Id);

                                var oupIdsUpdated = userEnterperiseIds.Except(duplicateUserEnterperiseIds);
                                if (oupIdsUpdated.Any())
                                {
                                    foreach (var md in oupIdsUpdated)
                                    {
                                        //md mapping
                                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, duplicateUser.Id, md);

                                        //add role group properties
                                        foreach (var role in duplicateUser.Roles.Select(c => c.Role.Name))
                                        {
                                            await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role, duplicateUser.Id, md);
                                        }
                                    }
                                }
                                user.IsDeleted = true;
                            }
                        }
                        //var tempUser = users.Where(x => x.Id == duplicateUser.Id).Select(x => x).FirstOrDefault();
                        //tempUser.IsDeleted = true;
                        i++;
                    }
                }
            }
            return i;
        }
    }
}
