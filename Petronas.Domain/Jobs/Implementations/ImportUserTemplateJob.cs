using ClosedXML.Excel;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Enums;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.Services.Impl.Services;
using Petronas.Domain.Services.Services;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using Petronas.Model.Enums;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs.Implementations
{
    public class ImportUserTemplateJob : ImportJobBase, IImportUserTemplateJob
    {
        #region Constructor

        public ImportUserTemplateJob()
        {
            _roleNameToRole = new Dictionary<string, ApplicationRole>();

            // Load list of roles if nothing has been loaded before.
            _validRoles = new List<string>
            {
                Constant.UserRole.UAUCReporter, Constant.UserRole.UAUCEndorser, Constant.UserRole.UAUCViewer,
                Constant.UserRole.UAUCDueDateExtensionApprover,
                Constant.UserRole.OPUAdministrator
            };
        }

        #endregion

        #region Properties

        private Dictionary<string, ApplicationRole> _roleNameToRole;

        private readonly List<string> _validRoles;

        #endregion

        #region Methods

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="importTemplateUploadHistoryId"></param>
        /// <returns></returns>
        public async Task ImportUserAsync(Guid importTemplateUploadHistoryId, Guid opuId)
        {
            ImportTemplateUploadHistory importTemplateUploadHistory = null;
            Dictionary<string, CredentialSource> credentialNameToCredentialSource;

            using (var dbContext = new PetronasDbContext())
            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null))
            {
                // Find the user import history.
                importTemplateUploadHistory = await unitOfWork
                    .ImportTemplateUploadHistoriesRepository
                    .GetQuery(x => x.Id == importTemplateUploadHistoryId && x.Progress == TemplateProgresses.Pending)
                    .FirstOrDefaultAsync();

                if (importTemplateUploadHistory == null)
                    throw new Exception($"User import history id {importTemplateUploadHistoryId} not found");

                // Because there are not many credential sources, we can take everything offline.
                credentialNameToCredentialSource = await unitOfWork.CredentialSourceRepository
                    .GetQuery()
                    .ToDictionaryAsync(credentialSource => credentialSource.DomainName,
                        credentialSource => credentialSource);

                // Find all valid roles in the system.
                var applicationRoles = await unitOfWork.RoleRepository.GetQuery(x => _validRoles.Contains(x.Name))
                    .ToListAsync();

                // Find loaded role names.
                var loadedRoleNames = applicationRoles.Select(x => x.Name).ToList();

                // Check whether any roles are missing or not.
                var unavailableApplicationRole = loadedRoleNames
                    .FirstOrDefault(loadedRoleName => !_validRoles.Contains(loadedRoleName));

                if (unavailableApplicationRole != null)
                    throw new Exception($"{unavailableApplicationRole} is not available in the database.");

                // Convert retrieved application roles into dictionary.
                _roleNameToRole = applicationRoles.ToDictionary(x => x.Name, x => x);
            }

            using (var uploadedExcelStream = new MemoryStream(importTemplateUploadHistory.Content))
            using (var workbook = new XLWorkbook(uploadedExcelStream))
            {
                // Read contractors from template files.
                try
                {
                    await HandleContractorsImportAsync(opuId, importTemplateUploadHistory.Id, workbook,
                        credentialNameToCredentialSource, _roleNameToRole);
                }
                catch (Exception ex)
                {

                    await UpdateImportHistoryAsync(importTemplateUploadHistoryId, workbook,
                       TemplateProgresses.Failed, ex.Message);
                }
            }
        }

        /// <summary>
        ///     Handle contractor import operation.
        /// </summary>
        /// <returns></returns>
        protected virtual async Task<List<ContractorRowModel>> HandleContractorsImportAsync(Guid opuId,
            Guid importTemplateUploadHistoryId, XLWorkbook xlWorkbook,
            Dictionary<string, CredentialSource> credentialNameToCredentialSource,
            Dictionary<string, ApplicationRole> roleNameToRole)
        {
            // Update the template record to be processing.
            await UpdateImportHistoryAsync(importTemplateUploadHistoryId, null, TemplateProgresses.Processing);

            // Errors counter.
            var errorsCounter = 0;

            // Initialize instance of user import analyzer service.
            IUserImportTemplateAnalyzerService userImportTemplateAnalyzerService =
                new UserImportTemplateAnalyzerService();

            // Get list of loaded contractors.
            var contractors = userImportTemplateAnalyzerService.FindContractorsFromExcelWorkbook(xlWorkbook,
                credentialNameToCredentialSource,
                roleNameToRole, ref errorsCounter);

            // Get list of loaded staffs.
            var staffs = userImportTemplateAnalyzerService.FindStaffsFromExcelWorkbook(xlWorkbook,
                credentialNameToCredentialSource,
                roleNameToRole, ref errorsCounter);


            // There is at least one error has been found in excel file.
            // Save the file back to the database and cancel the operation.
            if (errorsCounter > 0)
            {
                await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                    TemplateProgresses.Failed, "Validations have not been passed");
                return null;
            }


            // Enlist all pending users.
            var pendingUsers = contractors.Concat(staffs).ToList();

            var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null);

            // Find opu.
            var opu = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.Id == opuId)
                .FirstOrDefault();

            if (opu == null)
            {
                // Update the template record to be processing.
                await UpdateImportHistoryAsync(importTemplateUploadHistoryId, null, TemplateProgresses.Failed, $"Opu {opuId} not found");
                return null;
            }


            // List of usernames that need to be found.
            var usernames = new HashSet<string>();

            // List of usernames that need to be found.
            var emails = new HashSet<string>();
            foreach (var pendingUser in pendingUsers)
            {
                if (!string.IsNullOrWhiteSpace(pendingUser.Email))
                    emails.Add(pendingUser.Email);

                if (!string.IsNullOrWhiteSpace(pendingUser.Username))
                    usernames.Add(pendingUser.Username);

                if (!string.IsNullOrWhiteSpace(pendingUser.SuperiorLevel1Name))
                    usernames.Add(pendingUser.SuperiorLevel1Name);
            }

            // Find mapping between username or email to user
            var usernameToUser = await unitOfWork.UserRepository
                    .GetQueryWithInactive(x => usernames.Contains(x.UserName) || emails.Contains(x.Email)).GroupBy(c => c.UserName)
                    .ToDictionaryAsync(applicationUser => applicationUser.Key, applicationUser => applicationUser.FirstOrDefault());

            // Find mapping between email to user id.
            //var emailToUser = await unitOfWork.UserRepository
            //        .GetQueryWithInactive(x => ).GroupBy(c => c.Email)
            //        .ToDictionaryAsync(applicationUser => applicationUser.Key, applicationUser => applicationUser.FirstOrDefault());

            unitOfWork.Dispose();

            bool isDuplicateUser;
            bool isDuplicateOPU;

            // Build a list of users that will be uploaded to the system.
            foreach (var contractor in pendingUsers)
            {
                try
                {
                    var contractorwithoutEmail = UserHelper.UserNameWithoutEmail(contractor.Username);

                    var userUnitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null);
                    isDuplicateUser = false;
                    isDuplicateOPU = false;
                    // Find application user in the database.

                    var applicationUser = usernameToUser
                    .Where(x => x.Key.Equals(contractor.Username, StringComparison.InvariantCultureIgnoreCase)
                    || x.Key.Equals(contractorwithoutEmail, StringComparison.InvariantCultureIgnoreCase))
                    .Select(x => x.Value)
                    .FirstOrDefault();

                    // Check exist user.
                    if (applicationUser != null)
                    {
                        isDuplicateUser = true;

                        // Check User exist in Opu.
                        isDuplicateOPU = IsUserInOpu(userUnitOfWork, opuId, applicationUser.Id);
                        UpdateUserInfomation(contractor, applicationUser, usernameToUser, userImportTemplateAnalyzerService);
                        //Update user
                        userUnitOfWork.UserRepository.Update(applicationUser);
                    }
                    else
                    {
                        applicationUser = new ApplicationUser();
                        CreateNewUser(contractor, applicationUser, usernameToUser, userImportTemplateAnalyzerService);

                        if (contractor.CredentialSourceId == null)
                        {
                            await userUnitOfWork.UserRepository.CreateAsync(applicationUser, Constant.DefaultPassword);
                            isDuplicateUser = true;
                        }
                    }

                    if (!contractor.HasErrorAdded)
                    {
                        // Add new user
                        if (!isDuplicateUser)
                        {
                            applicationUser.Pin = string.IsNullOrEmpty(contractor.Pin) ? Constant.DefaultPin : contractor.Pin;
                            userUnitOfWork.UserRepository.Add(applicationUser);
                        }

                        // Mapping enterprise. Add user to new Opu
                        if (!isDuplicateOPU)
                        {
                            var mdUserEnterprise = new MDEnterpriseUserMapping();
                            mdUserEnterprise.UserId = applicationUser.Id;
                            mdUserEnterprise.MDEnterpriseId = opuId;
                            mdUserEnterprise.IsActive = true;
                            userUnitOfWork.MDEnterpriseUserMappingRepository.Add(mdUserEnterprise);
                        }

                        // Mapping user in role
                        foreach (var roleId in contractor.RoleIds)
                        {
                            if (applicationUser.Roles.All(t => t.RoleId != roleId))
                            {
                                applicationUser.Roles.Add(new ApplicationUserRole() { UserId = applicationUser.Id, RoleId = roleId });
                            }

                            //Add role group properties
                            var role = userUnitOfWork.RoleRepository.GetQuery().FirstOrDefault(c => c.Id == roleId);
                            if (role != null)
                            {
                                await UserHelper.AddRoleGroupPropertyUserMapping(userUnitOfWork,
                                role.Name, applicationUser.Id, opuId);
                            }

                        }

                        // Add valid message
                        contractor.Row.Cell((int)UserImportTemplateCells.ValidationMessage)
                           .SetValue("Record is valid.");
                    }
                    // Save validated records into the database.
                    await userUnitOfWork.SaveChangesAsync();
                    userUnitOfWork.Dispose();
                }
                catch (Exception exception)
                {
                    errorsCounter++;
                    string message;
                    if (exception.InnerException is DbEntityValidationException dbEntityValidationException)
                    {
                        // Retrieve the error messages as a list of strings.
                        var errorMessages = dbEntityValidationException.EntityValidationErrors
                            .SelectMany(x => x.ValidationErrors)
                            .Select(x => x.ErrorMessage);

                        // Join the list to a single string.
                        var fullErrorMessage = string.Join("; ", errorMessages);

                        // Combine the original exception message with the new one.
                        message = string.Concat(dbEntityValidationException.Message, " The validation errors are: ",
                            fullErrorMessage);
                    }
                    else
                    {
                        message = exception.Message;
                    }

                    contractor.Row.Cell((int)UserImportTemplateCells.ValidationMessage)
                    .SetValue(message);
                }
            }

            try
            {
                var totalRows = pendingUsers.Count();
                if (errorsCounter > 0)
                {
                    await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                        TemplateProgresses.Failed, $"{totalRows - errorsCounter} records have been added, {errorsCounter} records have been failed", totalRows - errorsCounter);
                    return null;
                }
                else
                {
                    // Update the report.
                    await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                        TemplateProgresses.Successful, null, totalRows);
                }
            }
            catch (Exception exception)
            {
                // Get the message of the exception.
                var message = exception.Message;

                if (exception.InnerException is DbEntityValidationException dbEntityValidationException)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbEntityValidationException.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    message = string.Concat(dbEntityValidationException.Message, " The validation errors are: ",
                        fullErrorMessage);
                }

                await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                    TemplateProgresses.Failed, message);
                return null;
            }

            return new List<ContractorRowModel>();
        }

        /// <summary>
        /// Check user exist in the opu
        /// </summary>
        /// <param name="opuId"></param>
        /// <param name="userId"></param>
        /// <returns>true if exist, false if not</returns>
        protected bool IsUserInOpu(IPetronasUnitOfWork unitOfWork, Guid opuId, Guid userId)
        {
            var userMappingOpu = unitOfWork
                            .MDEnterpriseUserMappingRepository.GetQuery()
                            .Where(x => x.MDEnterpriseId == opuId && x.UserId == userId);
            if (userMappingOpu.Any())
                return true;
            return false;
        }

        protected void CreateNewUser(ContractorRowModel contractor, ApplicationUser applicationUser, Dictionary<string, ApplicationUser> usernameToUser, IUserImportTemplateAnalyzerService userImportTemplateAnalyzerService)
        {
            var isActive = string.IsNullOrWhiteSpace(contractor.Row.Cell((int)UserImportTemplateCells.Active).Value.ToString().Trim())
                               ? true : contractor.Active;

            applicationUser.Id = Guid.NewGuid();
            applicationUser.FirstName = contractor.FirstName;
            applicationUser.LastName = contractor.LastName;
            applicationUser.DisplayName = contractor.DisplayName;
            applicationUser.IsActive = isActive;
            applicationUser.IsDeleted = false;
            applicationUser.InsertedById = Guid.Empty;
            applicationUser.InsertedAt = DateTime.Now;
            applicationUser.UpdatedById = Guid.Empty;
            applicationUser.UpdatedAt = DateTime.Now;
            applicationUser.CredentialSourceId = contractor.CredentialSourceId;
            applicationUser.Email = contractor.Email;
            applicationUser.EmailConfirmed = true;
            //applicationUser.PasswordHash = UserHelper.InitMd5(Constant.DefaultPassword);
            applicationUser.UserName = contractor.Username;
            applicationUser.Pin = contractor.Pin;

            // Assign superior id if there exists one.
            if (!string.IsNullOrWhiteSpace(contractor.SuperiorLevel1Name) && usernameToUser.ContainsKey(contractor.SuperiorLevel1Name))
                applicationUser.SuperiorLevel1 = userImportTemplateAnalyzerService
                    .FindValueInDictionary(usernameToUser, contractor.SuperiorLevel1Name)?.Id;
        }

        protected void UpdateUserInfomation(ContractorRowModel contractor, ApplicationUser applicationUser, Dictionary<string, ApplicationUser> usernameToUser, IUserImportTemplateAnalyzerService userImportTemplateAnalyzerService)
        {
            var isActive = string.IsNullOrWhiteSpace(contractor.Row.Cell((int)UserImportTemplateCells.Active).Value.ToString().Trim())
                            ? applicationUser.IsActive : contractor.Active;

            applicationUser.FirstName = contractor.FirstName;
            applicationUser.LastName = contractor.LastName;
            applicationUser.DisplayName = contractor.DisplayName;
            applicationUser.IsActive = isActive;
            applicationUser.UpdatedAt = DateTime.Now;
            //applicationUser.CredentialSourceId = contractor.CredentialSourceId;
            //applicationUser.Email = contractor.Email;
            //applicationUser.UserName = contractor.Username;
            applicationUser.Pin = contractor.Pin;

            // Assign superior id if there exists one.
            if (!string.IsNullOrWhiteSpace(contractor.SuperiorLevel1Name) && usernameToUser.ContainsKey(contractor.SuperiorLevel1Name))
            {
                applicationUser.SuperiorLevel1 = userImportTemplateAnalyzerService
                               .FindValueInDictionary(usernameToUser, contractor.SuperiorLevel1Name)?.Id;
            }
            else
            {
                applicationUser.SuperiorLevel1 = null;
            }

        }
        #endregion
    }
}