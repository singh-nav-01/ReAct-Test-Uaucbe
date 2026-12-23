using ClosedXML.Excel;
using Petronas.Core.Common;
using Petronas.Data.Managers;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.Services.Services;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Petronas.Domain.Services.Impl.Services
{
    public class UserImportTemplateAnalyzerService : BaseUserImportAnalyzerService, IUserImportTemplateAnalyzerService
    {
        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <returns></returns>
        public virtual List<ContractorRowModel> FindContractorsFromExcelWorkbook(XLWorkbook xlWorkbook,
            Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource,
            Dictionary<string, ApplicationRole> nameToRole,
            ref int errorsCounter)
        {
            // Contractor sheet.
            var contractorSheet = xlWorkbook.Worksheet(UserImportTemplateSheetNameConstant.Contractor);

            // Find contractors from excel.
            var contractors = FindContractorsFromExcelWorkbook(xlWorkbook, contractorSheet, credentialSourceNameToCredentialSource,
                nameToRole, ref errorsCounter);

            return new List<ContractorRowModel>()
                .Concat(contractors)
                //.Concat(staffs)
                .ToList();

        }

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <returns></returns>
        public virtual List<ContractorRowModel> FindStaffsFromExcelWorkbook(XLWorkbook xlWorkbook,
            Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource,
            Dictionary<string, ApplicationRole> nameToRole,
            ref int errorsCounter)
        {
            // Contractor sheet.
            var staffWorksheet = xlWorkbook.Worksheet(UserImportTemplateSheetNameConstant.Staff);
            return FindStaffsFromExcelWorkbook(xlWorkbook, staffWorksheet, credentialSourceNameToCredentialSource,
                nameToRole, ref errorsCounter);
        }


        /// <summary>
        /// Find contractor from specific workbook and worksheet.
        /// </summary>
        /// <param name="xlWorkbook"></param>
        /// <param name="worksheet"></param>
        /// <param name="credentialSourceNameToCredentialSource"></param>
        /// <param name="nameToRole"></param>
        /// <param name="errorsCounter"></param>
        /// <returns></returns>
        protected virtual List<ContractorRowModel> FindContractorsFromExcelWorkbook(XLWorkbook xlWorkbook, IXLWorksheet worksheet,
            Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource,
            Dictionary<string, ApplicationRole> nameToRole,
            ref int errorsCounter)
        {
            // Get all rows in the contractor sheet.
            var rows = worksheet.Rows();

            // Whether current row is the first row or not.
            // First row contains fields header, therefore, it should be ignored.
            var bIsFirstRow = true;

            // List of contractor rows.
            var contractors = new List<ContractorRowModel>();

            var listEmails = rows.Select(row => row.Cell((int)UserImportTemplateCells.Email).Value.ToString().Trim()).ToList();
            foreach (var row in rows)
            {
                if (bIsFirstRow)
                {
                    bIsFirstRow = false;
                    continue;
                }

                // Credential source analyze.
                var superiorLevel1UserName = row.Cell((int)UserImportTemplateCells.SuperiorLevel1)?.Value?.ToString();

                var email = row.Cell((int)UserImportTemplateCells.Email).Value.ToString().Trim();
                var userName = row.Cell((int)UserImportTemplateCells.UserName).Value.ToString().Trim();
                var firstName = row.Cell((int)UserImportTemplateCells.FirstName).Value.ToString().Trim();
                var lastName = row.Cell((int)UserImportTemplateCells.LastName).Value.ToString().Trim();
                var pin = row.Cell((int)UserImportTemplateCells.Pin).Value.ToString().Trim();

                Regex regex = new Regex(@"^[0-9]{6}$");

                // Initialize contractor information.
                var contractor = new ContractorRowModel(worksheet, row);
                contractor.Email = email;
                contractor.FirstName = firstName;
                contractor.LastName = lastName;
                contractor.Pin = (!string.IsNullOrEmpty(pin) && regex.IsMatch(pin)) ? pin : Constant.DefaultPin;
                contractor.CredentialSourceId = null;
                contractor.SuperiorLevel1Name = superiorLevel1UserName;
                // Update contractor user name.
                contractor.Username = userName;

                // Whether user is active or not.
                contractor.Active = FindBoolean(row.Cell((int)UserImportTemplateCells.Active).Value);

                if (string.IsNullOrWhiteSpace(email))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"Email is blank. This record will be ignored.");

                    contractor.HasErrorAdded = true;
                    continue;
                }

                // Validate email address.
                if (!IsValidEmailAddress(email))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{email} is not valid.");
                    errorsCounter++;
                    contractor.HasErrorAdded = true;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{email} is not valid.");
                    errorsCounter++;
                    contractor.HasErrorAdded = true;
                    continue;
                }

                // Find username
                if (string.IsNullOrWhiteSpace(userName))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue("Required column is missing.");
                    errorsCounter++;
                    contractor.HasErrorAdded = true;
                    continue;
                }

                // validate first name and last name
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue("Required column is missing.");
                    errorsCounter++;
                    contractor.HasErrorAdded = true;
                    continue;
                }
                contractor.DisplayName = $"{contractor.FirstName} {contractor.LastName}";

                var numberOfDuplicateUser = listEmails.Count(e => e.Equals(email, StringComparison.InvariantCultureIgnoreCase));
                if (numberOfDuplicateUser > 1)
                {
                    // worksheet.Cell(,(int)UserImportTemplateCells.ValidationMessage, )
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                    .SetValue($"{email} is duplicated.");
                    errorsCounter++;
                    contractor.HasErrorAdded = true;
                    continue;
                }


                // User is a reporter.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsReporter).Value))
                {
                    var reporterRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCReporter)?.Id;
                    if (reporterRoleId != null)
                        contractor.RoleIds.Add(reporterRoleId.Value);
                }

                // User is an endorser.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsEndorser).Value))
                {
                    var endorserRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCEndorser)?.Id;
                    if (endorserRoleId != null)
                        contractor.RoleIds.Add(endorserRoleId.Value);
                }

                // User is a viewer.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsViewer).Value))
                {
                    var viewerRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCViewer)?.Id;
                    if (viewerRoleId != null)
                        contractor.RoleIds.Add(viewerRoleId.Value);
                }

                // User is a due date extension approver.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsDueDateExtensionApprover).Value))
                {
                    var dueDateExtensionApprover = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCDueDateExtensionApprover)?.Id;
                    if (dueDateExtensionApprover != null)
                        contractor.RoleIds.Add(dueDateExtensionApprover.Value);
                }

                // User is opu administrator.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsOpuAdministrator).Value))
                {
                    var opuAdministratorRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.OPUAdministrator)?.Id;
                    if (opuAdministratorRoleId != null)
                        contractor.RoleIds.Add(opuAdministratorRoleId.Value);
                }

                // If user has no role, set default role viewer
                if (string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsOpuAdministrator).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsDueDateExtensionApprover).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsEndorser).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsReporter).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsViewer).Value.ToString().Trim()))
                {
                    var viewerRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCViewer)?.Id;
                    contractor.RoleIds.Add(viewerRoleId.Value);
                    contractor.IsViewer = true;
                }

                // Email is invalid.
                if (string.IsNullOrWhiteSpace(contractor.Email))
                {
                    errorsCounter++;
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{Constant.UserRole.OPUAdministrator} is not available in database");
                    contractor.HasErrorAdded = true;
                    continue;
                }

                // Mark the row as valid.
                row.Cell((int)UserImportTemplateCells.ValidationMessage)
                    .SetValue($"Validation has been passed.");

                // Add credential source to list.
                contractors.Add(contractor);
            }

            return contractors;
        }

        /// <summary>
        /// Find contractor from specific workbook and worksheet.
        /// </summary>
        /// <param name="xlWorkbook"></param>
        /// <param name="worksheet"></param>
        /// <param name="credentialSourceNameToCredentialSource"></param>
        /// <param name="nameToRole"></param>
        /// <param name="errorsCounter"></param>
        /// <returns></returns>
        protected virtual List<ContractorRowModel> FindStaffsFromExcelWorkbook(XLWorkbook xlWorkbook, IXLWorksheet worksheet,
            Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource,
            Dictionary<string, ApplicationRole> nameToRole,
            ref int errorsCounter)
        {
            // Get all rows in the contractor sheet.
            var rows = worksheet.Rows();

            // Whether current row is the first row or not.
            // First row contains fields header, therefore, it should be ignored.
            var bIsFirstRow = true;

            // List of contractor rows.
            var staffs = new List<ContractorRowModel>();

            // List emails by credential source that has ADFS account
            var emailsByCredentialSource = new Dictionary<string, List<string>>();
            var listEmails = rows.Select(row => row.Cell((int)UserImportTemplateCells.Email).Value.ToString().Trim()).ToList();
            var listCredential = credentialSourceNameToCredentialSource.Select(x => x.Key).ToList();
            listCredential.ForEach(credital => emailsByCredentialSource.Add(credital, new List<string>()));

            // List of username that must be searched.
            var usernames = new HashSet<string>();
            foreach (var row in rows)
            {
                if (bIsFirstRow)
                {
                    bIsFirstRow = false;
                    continue;
                }

                // Credential source analyze.
                var credentialSourceName = row.Cell((int)UserImportTemplateCells.CredentialSourceName)?.Value?.ToString();
                var credentialSourceRow = FindValueInDictionary(credentialSourceNameToCredentialSource, credentialSourceName);
                var credentialSourceId = FindValueInDictionary(credentialSourceNameToCredentialSource, credentialSourceName)?.Id;

                var email = row.Cell((int)UserImportTemplateCells.Email).Value.ToString().Trim();
                var userName = row.Cell((int)UserImportTemplateCells.UserName).Value.ToString().Trim();
                var firstName = row.Cell((int)UserImportTemplateCells.FirstName).Value.ToString().Trim();
                var lastName = row.Cell((int)UserImportTemplateCells.LastName).Value.ToString().Trim();
                var pin = row.Cell((int)UserImportTemplateCells.Pin).Value.ToString().Trim();

                Regex regex = new Regex(@"^[0-9]{6}");
                // Initialize contractor information.
                var staff = new ContractorRowModel(worksheet, row);
                staff.Email = email;
                staff.Pin = (!string.IsNullOrEmpty(pin) && regex.IsMatch(pin)) ? pin : Constant.DefaultPin;
                staff.CredentialSourceId = credentialSourceNameToCredentialSource.Where(x =>
                        x.Key.Equals(credentialSourceName, StringComparison.InvariantCultureIgnoreCase))
                    .Select(x => x.Value)
                    .FirstOrDefault()?.Id;
                staff.FirstName = firstName;
                staff.LastName = lastName;
                staff.CredentialSourceName = credentialSourceName;

                // Whether user is active or not.
                staff.Active = FindBoolean(row.Cell((int)UserImportTemplateCells.Active).Value);

                if (string.IsNullOrWhiteSpace(email))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"Email is blank. This record will be ignored.");
                    continue;
                }

                // Validate email address.
                if (!IsValidEmailAddress(email))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{email} is not valid.");
                    staff.HasErrorAdded = true;
                    errorsCounter++;
                    continue;
                }

                // Find username from email address.
                if (!FindUsernameFromEmailAddress(email, out var username))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{email} is not valid.");
                    errorsCounter++;
                    staff.HasErrorAdded = true;
                    continue;
                }

                if (credentialSourceId == null)
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue("Credential Source is missing.");
                    errorsCounter++;
                    staff.HasErrorAdded = true;
                    continue;
                }

                // Update contractor username.
                staff.Username = credentialSourceName != "ENGENOILNET" ? staff.CredentialSourceName + "\\" + username : staff.CredentialSourceName + "\\" + userName;

                // validate first name and last name
                if ((credentialSourceName != "SEARAH" && credentialSourceName != "KLCC")
                    && (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName)))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue("Required column is missing.");
                    errorsCounter++;
                    staff.HasErrorAdded = true;
                    continue;
                }
                staff.DisplayName = $"{staff.FirstName} {staff.LastName}";


                var numberOfDuplicateUser = listEmails.Count(e => e.Equals(email, StringComparison.InvariantCultureIgnoreCase));
                if (numberOfDuplicateUser > 1)
                {
                    // worksheet.Cell(,(int)UserImportTemplateCells.ValidationMessage, )
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                    .SetValue($"{email} is duplicated.");
                    errorsCounter++;
                    staff.HasErrorAdded = true;
                    continue;
                }


                if (usernames.Contains(username))
                {
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{username} is duplicated.");
                    errorsCounter++;
                    staff.HasErrorAdded = true;
                    continue;
                }

                usernames.Add(staff.Username);

                // User is a reporter.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsReporter).Value))
                {
                    var reporterRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCReporter)?.Id;
                    if (reporterRoleId != null)
                    {
                        staff.RoleIds.Add(reporterRoleId.Value);
                        staff.IsReporter = true;
                    }
                }

                // User is an endorser.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsEndorser).Value))
                {
                    var endorserRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCEndorser)?.Id;
                    if (endorserRoleId != null)
                    {
                        staff.RoleIds.Add(endorserRoleId.Value);
                        staff.IsEndorser = true;
                    }
                }

                // User is a viewer.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsViewer).Value))
                {
                    var viewerRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCViewer)?.Id;
                    if (viewerRoleId != null)
                    {
                        staff.RoleIds.Add(viewerRoleId.Value);
                        staff.IsViewer = true;
                    }
                }

                // User is a due date extension approver.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsDueDateExtensionApprover).Value))
                {
                    var dueDateExtensionApprover = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCDueDateExtensionApprover)?.Id;
                    if (dueDateExtensionApprover != null)
                    {
                        staff.RoleIds.Add(dueDateExtensionApprover.Value);
                        staff.IsDueDateExtensionApprover = true;
                    }
                }

                // User is opu administrator.
                if (FindBoolean(row.Cell((int)UserImportTemplateCells.IsOpuAdministrator).Value))
                {
                    var opuAdministratorRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.OPUAdministrator)?.Id;
                    if (opuAdministratorRoleId != null)
                    {
                        staff.RoleIds.Add(opuAdministratorRoleId.Value);
                        staff.IsOpuAdministrator = true;
                    }
                }

                // If user has no role, set default role viewer
                if (string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsOpuAdministrator).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsDueDateExtensionApprover).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsEndorser).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsReporter).Value.ToString().Trim())
                    && string.IsNullOrEmpty(row.Cell((int)UserImportTemplateCells.IsViewer).Value.ToString().Trim()))
                {
                    var viewerRoleId = FindValueInDictionary(nameToRole, Constant.UserRole.UAUCViewer)?.Id;
                    staff.RoleIds.Add(viewerRoleId.Value);
                    staff.IsViewer = true;
                }

                // Email is invalid.
                if (string.IsNullOrWhiteSpace(staff.Email))
                {
                    errorsCounter++;
                    row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue($"{Constant.UserRole.OPUAdministrator} is not available in database");
                    staff.HasErrorAdded = true;
                    continue;
                }

                // Mark the row as valid.
                row.Cell((int)UserImportTemplateCells.ValidationMessage)
                    .SetValue($"Validation has been passed.");

                if (!string.IsNullOrEmpty(credentialSourceRow.UserName) &&
                    !string.IsNullOrEmpty(credentialSourceRow.Password) &&
                    !string.IsNullOrEmpty(credentialSourceRow.ConnectionString))
                {
                    emailsByCredentialSource[staff.CredentialSourceName].Add(staff.Email);
                }
                else if (string.IsNullOrEmpty(userName))
                {
                    errorsCounter++;
                    staff.Row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue("Required column is missing.");
                    staff.HasErrorAdded = true;
                    continue;
                }

                // Add credential source to list.
                staffs.Add(staff);
            }

            // Find ad user information from usernames.
            var adHelper = new NewADHelper();
            var directoryManager = new DirectoryManager();

            var petronasDomainPrefix = @"SEARAH\";

            Dictionary<string, UserInformationViewModel> adUsernameToAdUserByEmail = null;

            Dictionary<string, UserInformationViewModel> adUsernameToAdUser = null;
            adUsernameToAdUser = adHelper.SearchAdUsersByCredentialSource(emailsByCredentialSource, credentialSourceNameToCredentialSource)
                                        .ToDictionary(adUser => adUser.Email, adUser => adUser);

            // get user from ADFS by email
            //var emails = staffs.Select(staff => staff.Email);
            //if (emails.Any())
            //{
            //    var adfsUsers = adHelper.SearchAdUsers(null, emails.ToList(),
            //            directoryManager.AdConnectionString, directoryManager.AdUsername, directoryManager.AdPassword,
            //            false);
            //    adUsernameToAdUserByEmail = adfsUsers.ToDictionary(adUser => adUser.Email, adUser => adUser);
            //    //adUsernameToAdUserByUsername = adfsUsers.ToDictionary(adUser => adUser.UserName, adUser => adUser);
            //}

            foreach (var staff in staffs)
            {
                try
                {
                    //bypass validate ADFS user for non-petronas staff
                    //if (!staff.Username.Contains(petronasDomainPrefix))
                    //{
                    //    //staff.FirstName = string.Empty;
                    //    //staff.LastName = string.Empty;

                    //    continue;
                    //}

                    if (!emailsByCredentialSource[staff.CredentialSourceName].Any())
                    {
                        //staff.FirstName = string.Empty;
                        //staff.LastName = string.Empty;


                        continue;
                    }

                    if (adUsernameToAdUser != null)
                    {
                        var adUser = FindValueInDictionary(adUsernameToAdUser, staff.Email);

                        //if (adUser == null)
                        //{
                        //    adUser = adUsernameToAdUserByUsername != null ? FindValueInDictionary(adUsernameToAdUserByUsername, staff.Username) : null;
                        //}

                        if (adUser == null)
                        {
                            errorsCounter++;
                            staff.Row.Cell((int)UserImportTemplateCells.ValidationMessage)
                                .SetValue($"{staff.Email} cannot be found in ADFS");
                            staff.HasErrorAdded = true;
                            staff.ValidationMessage = $"{staff.Email} cannot be found in ADFS";
                            continue;
                        }

                        staff.Username = staff.CredentialSourceName != "ENGENOILNET" ? staff.CredentialSourceName + "\\" + adUser.UserName : staff.CredentialSourceName + "\\" + staff.Username;
                        staff.FirstName = adUser.FirstName;
                        staff.LastName = adUser.LastName;
                        staff.DisplayName = adUser.DisplayName;
                    }
                }
                catch (Exception exception)
                {
                    errorsCounter++;
                    staff.Row.Cell((int)UserImportTemplateCells.ValidationMessage)
                        .SetValue(exception.Message);
                    staff.HasErrorAdded = true;
                    staff.ValidationMessage = exception.Message;
                }

            }

            return staffs;
        }
    }
}