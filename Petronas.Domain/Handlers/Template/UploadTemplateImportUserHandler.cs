using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Template;
using Petronas.Domain.Models.UserTemplates;
using Petronas.Domain.Services;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;

namespace Petronas.Domain.Handlers.Template
{
    internal class UploadTemplateImportUserHandler : BaseHandler,
        ICommandHandler<UploadTemplateImportUserCommand, byte[]>
    {
        #region Constructor

        public UploadTemplateImportUserHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork,
            IImportUserTemplateService importUserTemplateService) :
            base(unitOfWork)
        {
            _importUserTemplateService = importUserTemplateService;
        }

        #endregion

        #region Methods

        public async Task<byte[]> ExecuteAsync(UploadTemplateImportUserCommand request)
        {
            var usernameToUserMap = new Dictionary<string, ApplicationUser>();
            var roleNameToRoleMap = new Dictionary<string, ApplicationRole>();
            var opuNameToOpu = new Dictionary<string, MDEnterprise>();
            var roleGroupNameToRoleGroupmap = new Dictionary<string, MDRoleGroupProperty>();
            var credentialNames = new List<string>();

            var designatedWorkbookStream = new MemoryStream();
            var outputStream = new MemoryStream();

            #region Read users from excel files

            // Open to read work book.
            using (var uploadedExcelStream = new MemoryStream(request.UploadedFileContent))
            using (var workbook = new XLWorkbook(uploadedExcelStream))
            {
                // Get list of users.
                var loadUsersTask = _importUserTemplateService.LoadUsersAsync(workbook);

                // Get list of username - role name pairs.
                var loadUserRolePairsTask = _importUserTemplateService.LoadUserRolePairsAsync(workbook);

                // Get list of user - opu pairs.
                var loadUserOpuPairsTask = _importUserTemplateService.LoadUserOpuAsync(workbook);

                // Get list of username - role group pairs
                var loadUsernameRoleGroupNamePairsTask =
                    _importUserTemplateService.LoadUserRoleGroupPairsAsync(workbook);

                await Task.WhenAll(loadUsersTask, loadUserRolePairsTask, loadUserOpuPairsTask,
                    loadUsernameRoleGroupNamePairsTask);

                var users = loadUsersTask.Result;
                var userRolePairs = loadUserRolePairsTask.Result;
                var userOpuPairs = loadUserOpuPairsTask.Result;
                var usernameRoleGroupPairs = loadUsernameRoleGroupNamePairsTask.Result;


                // Get total list of usernames that need to be check.
                var validatingUsernames = users.Select(x => x.Username)
                    .Concat(userRolePairs.Select(x => x.Username))
                    .Concat(userOpuPairs.Select(x => x.Username))
                    .Concat(usernameRoleGroupPairs.Select(x => x.Username))
                    .Distinct()
                    .ToList();

                // Get user domains.
                credentialNames = users
                   .Where(x => !string.IsNullOrEmpty(x.Username) &&
                               x.Username.IndexOf("\\", StringComparison.InvariantCultureIgnoreCase) != -1)
                   .Select(x =>
                   {
                       var parts = x.Username.Split('\\');
                       return parts[0];
                   })
                   .Distinct()
                   .ToList();

                // Get list of opus in the system.
                var findingOpus = userOpuPairs
                    .Select(x => x.Opu)
                    .Distinct()
                    .ToList();

                // Get list of roles in the system.
                var findingRoles = userRolePairs
                    .Select(x => x.Role)
                    .Distinct()
                    .ToList();

                // Get list of role group in the system.
                var findingRoleGroups = usernameRoleGroupPairs
                    .Select(x => x.RoleGroup)
                    .Distinct()
                    .ToList();

                // Get existing user.
                var loadExistingUsersTask = GetExistingUsersAsync(validatingUsernames);
                var loadExistingOpusTask = GetExistingEnterprisesAsync(findingOpus);
                var loadExistingRolesTask = GetExistingRolesAsync(findingRoles);
                var loadExistingRoleGroupTask = GetExistingRoleGroupsAsync(findingRoleGroups);

                await Task.WhenAll(loadExistingUsersTask, loadExistingOpusTask, loadExistingRolesTask,
                    loadExistingRoleGroupTask);

                var existingUsers = loadExistingUsersTask.Result;
                var existingOpus = loadExistingOpusTask.Result;
                var existingRoles = loadExistingRolesTask.Result;
                var existingRoleGroups = loadExistingRoleGroupTask.Result;

                // Update username - user map.
                usernameToUserMap = existingUsers
                    .ToDictionary(x => x.UserName, x => x);

                // Update opu name - opu map.
                opuNameToOpu = existingOpus
                    .ToDictionary(x => x.Name, x => x);

                // Update role name - role map.
                roleNameToRoleMap = existingRoles
                    .ToDictionary(x => x.Name, x => x);

                roleGroupNameToRoleGroupmap = existingRoleGroups
                    .GroupBy(x => x.Name)
                    .Select(x => x.First())
                    .ToDictionary(x => x.Name, x => x);

                // Update user 
                workbook.SaveAs(designatedWorkbookStream);
            }

            using (var designatedWorkbook = new XLWorkbook(designatedWorkbookStream))
            {
                // Import missing credential.
                var credentialNameToCredentialMap = await _importUserTemplateService
                    .ImportMissingCredentialsAsync(credentialNames);

                usernameToUserMap = await _importUserTemplateService
                    .UpdateUsersAsync(designatedWorkbook, usernameToUserMap, credentialNameToCredentialMap);

                await _importUserTemplateService
                    .UpdateUserOpusAsync(designatedWorkbook, usernameToUserMap, opuNameToOpu);

                await _importUserTemplateService
                    .UpdateUserRolesAsync(designatedWorkbook, roleNameToRoleMap, usernameToUserMap);

                await _importUserTemplateService
                    .UpdateUserRoleGroupPairsAsync(designatedWorkbook, usernameToUserMap, roleGroupNameToRoleGroupmap);

                designatedWorkbook.Save();
                outputStream.Seek(0, SeekOrigin.Begin);
                designatedWorkbook.SaveAs(outputStream);
            }

            #endregion

            return outputStream.ToArray();
        }

        #endregion

        #region Properties

        /// <summary>
        /// How many users should be checked in one request.
        /// </summary>
        protected const int UserBatchSize = 100;

        /// <summary>
        /// How many roles should be checked in one request.
        /// </summary>
        protected const int RoleBatchSize = 100;

        /// <summary>
        /// How many enterprises should be checked in one request.
        /// </summary>
        protected const int EnterpriseBatchSize = 100;

        /// <summary>
        /// How many role group names should be checked in one request.
        /// </summary>
        protected const int RoleGroupNameBatchSize = 100;

        /// <summary>
        /// How many domains should be checked in one request.
        /// </summary>
        protected const int DomainBatchSize = 100;

        private readonly IImportUserTemplateService _importUserTemplateService;

        #endregion

        #region Internal methods

        protected Task<List<ApplicationUser>> GetExistingUsersAsync(List<string> usernames)
        {
            var dbContext = new PetronasDbContext();
            var aspNetUsers = dbContext.Users.AsQueryable();

            aspNetUsers =
                aspNetUsers.Where(aspNetUser => usernames.Any(username => aspNetUser.UserName == username));

            return aspNetUsers.ToListAsync();
        }

        /// <summary>
        ///     Get list of existing role asynchronously.
        /// </summary>
        /// <param name="roleNames"></param>
        /// <returns></returns>
        protected Task<List<ApplicationRole>> GetExistingRolesAsync(List<string> roleNames)
        {
            var dbContext = new PetronasDbContext();
            return dbContext.Roles.Where(role => roleNames.Any(roleName => role.Name == roleName)).ToListAsync();
        }

        /// <summary>
        ///     Get list of available enterprises.
        /// </summary>
        /// <param name="enterpriseNames"></param>
        /// <returns></returns>
        protected Task<List<MDEnterprise>> GetExistingEnterprisesAsync(List<string> enterpriseNames)
        {
            var dbContext = new PetronasDbContext();
            return dbContext.MDEnterprises.Where(mdEnterprise =>
                    enterpriseNames.Any(enterpriseName => enterpriseName == mdEnterprise.Name))
                .ToListAsync();
        }

        /// <summary>
        ///     Get list of available enterprises.
        /// </summary>
        /// <param name="roleGroupNames"></param>
        /// <returns></returns>
        protected Task<List<MDRoleGroupProperty>> GetExistingRoleGroupsAsync(List<string> roleGroupNames)
        {
            var dbContext = new PetronasDbContext();
            return dbContext.MDRoleGroupProperties.Where(mdRoleGroupProperty =>
                    roleGroupNames.Any(roleGroupName => roleGroupName == mdRoleGroupProperty.Name))
                .ToListAsync();
        }

        /// <summary>
        ///     Get list of available enterprises.
        /// </summary>
        /// <param name="credentialNames"></param>
        /// <returns></returns>
        protected Task<List<CredentialSource>> GetExistingCredentialsAsync(List<string> credentialNames)
        {
            var dbContext = new PetronasDbContext();
            return dbContext.CredentialSources.Where(credentialSource =>
                    credentialNames.Any(credentialName => credentialSource.DomainName.Equals(credentialName)))
                .ToListAsync();
        }

        /// <summary>
        ///     Split an original list to multiple sub lists.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="originalList"></param>
        /// <param name="iChunkSize"></param>
        /// <returns></returns>
        protected List<List<T>> SplitListIntoBatches<T>(List<T> originalList, int iChunkSize)
        {
            return originalList
                .Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / iChunkSize)
                .Select(x => x.Select(v => v.Value).ToList())
                .ToList();
        }

        /// <summary>
        ///     Load existing user ids
        /// </summary>
        /// <param name="usernames"></param>
        /// <returns></returns>
        protected async Task<IEnumerable<ApplicationUser>> LoadExistingUsersAsync(List<string> usernames)
        {
            // List of observables to be completed.
            var observables = new List<Task<List<ApplicationUser>>>();

            // Split users into batches.
            var userBatches = SplitListIntoBatches(usernames, UserBatchSize);

            foreach (var userBatch in userBatches)
            {
                var loadExistingUsersTask = GetExistingUsersAsync(userBatch);
                observables.Add(loadExistingUsersTask);
            }

            var users = await Task.WhenAll(observables);
            return users.SelectMany(x => x);
        }

        /// <summary>
        ///     Load existing role from database.
        /// </summary>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        protected async Task<IEnumerable<ApplicationRole>> LoadExistingUserRole(List<string> roleIds)
        {
            var observables = new List<Task<List<ApplicationRole>>>();
            var roleBatches = SplitListIntoBatches(roleIds, RoleBatchSize);

            foreach (var roleBatch in roleBatches)
            {
                var loadExistingRolesObservable = GetExistingRolesAsync(roleBatch);

                observables.Add(loadExistingRolesObservable);
            }

            var completedTaskResults = await Task.WhenAll(observables);
            return completedTaskResults
                .SelectMany(x => x);
        }

        /// <summary>
        ///     Load existing opu.
        /// </summary>
        /// <param name="enterpriseNames"></param>
        /// <returns></returns>
        protected async Task<IEnumerable<MDEnterprise>> LoadExistingOpus(List<string> enterpriseNames)
        {
            var observables = new List<Task<List<MDEnterprise>>>();
            var opuBatches = SplitListIntoBatches(enterpriseNames, EnterpriseBatchSize);

            foreach (var opuBatch in opuBatches)
            {
                var loadExistingEnterpriseObservable = GetExistingEnterprisesAsync(opuBatch);
                observables.Add(loadExistingEnterpriseObservable);
            }

            var completedTaskResults = await Task.WhenAll(observables);
            return completedTaskResults
                .SelectMany(x => x);
        }

        /// <summary>
        /// Load existing credentials.
        /// </summary>
        /// <param name="credentialNames"></param>
        /// <returns></returns>
        protected async Task<IEnumerable<CredentialSource>> LoadExistingCredentials(List<string> credentialNames)
        {
            var observables = new List<Task<List<CredentialSource>>>();
            var credentialNameBatches = SplitListIntoBatches(credentialNames, DomainBatchSize);

            foreach (var credentialNameBatch in credentialNameBatches)
            {
                var loadExistingCredentialObservable = GetExistingCredentialsAsync(credentialNameBatch);
                observables.Add(loadExistingCredentialObservable);
            }

            var completedTaskResults = await Task.WhenAll(observables);
            return completedTaskResults
                .SelectMany(x => x);
        }

        /// <summary>
        ///     Load existing opu.
        /// </summary>
        /// <param name="roleGroupNames"></param>
        /// <returns></returns>
        protected async Task<IEnumerable<MDRoleGroupProperty>> LoadExistingRoleGroup(List<string> roleGroupNames)
        {
            var observables = new List<Task<List<MDRoleGroupProperty>>>();
            var roleGroupNameBatches = SplitListIntoBatches(roleGroupNames, RoleGroupNameBatchSize);

            foreach (var roleGroupNameBatch in roleGroupNameBatches)
            {
                var loadExistingRoleGroupNamesObservable = GetExistingRoleGroupsAsync(roleGroupNameBatch);
                observables.Add(loadExistingRoleGroupNamesObservable);
            }

            var completedTaskResults = await Task.WhenAll(observables);
            return completedTaskResults
                .SelectMany(x => x);
        }

        #endregion
    }
}