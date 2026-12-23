using ClosedXML.Excel;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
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
    public class ImportLocationStructureJob : ImportJobBase, IImportLocationStructureJob
    {
        #region Properties

        #endregion

        #region Constructor

        #endregion

        #region Methods

        public virtual async Task ImportLocationStructureAsync(Guid importTemplateUploadHistoryId, Guid selectedOpuId)
        {
            ImportTemplateUploadHistory importTemplateUploadHistory = null;
            using (var dbContext = new PetronasDbContext())
            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null))
            {
                // Find the user import history.
                importTemplateUploadHistory = await unitOfWork
                    .ImportTemplateUploadHistoriesRepository
                    .GetQuery(x => x.Id == importTemplateUploadHistoryId && x.Progress == TemplateProgresses.Pending)
                    .FirstOrDefaultAsync();

                if (importTemplateUploadHistory == null)
                    throw new Exception($"Import history id {importTemplateUploadHistoryId} not found");
            }

            using (var uploadedExcelStream = new MemoryStream())
            {
                uploadedExcelStream.Write(importTemplateUploadHistory.Content, 0, importTemplateUploadHistory.Content.Length);
                using (var workbook = new XLWorkbook(uploadedExcelStream))
                {
                    await HandleLocationsImportAsync(importTemplateUploadHistory.Id, workbook,
                        selectedOpuId);

                }
            }
        }

        /// <summary>
        /// Handle locations import operation.
        /// </summary>
        /// <param name="importTemplateUploadHistoryId"></param>
        /// <param name="xlWorkbook"></param>
        /// <param name="selectedOpuId"></param>
        /// <returns></returns>
        protected virtual async Task HandleLocationsImportAsync(Guid importTemplateUploadHistoryId,
     XLWorkbook xlWorkbook, Guid selectedOpuId)
        {
            try
            {
                var errorsCounter = 0;
                var loadLocationStructureExcelResult = LoadLocationStructureRows(xlWorkbook, ref errorsCounter);

                // After quick validation has been done. If there are any validation errors exist, halt the operation.
                if (errorsCounter > 0)
                {
                    await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook, TemplateProgresses.Failed,
                        "Validation hasn't been passed.");

                    return;
                }

                // Rows that have been loaded from template file.
                var locationRows = loadLocationStructureExcelResult.LocationStructureRows;

                if (locationRows.Count < 1)
                {
                    await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook, TemplateProgresses.Failed,
                        "No valid record is found", 0);
                    return;
                }

                // Mark the file to be processed.
                await UpdateImportHistoryAsync(importTemplateUploadHistoryId, null, TemplateProgresses.Processing);

                // Unique records that have been loaded from excel file.
                var uniqueLocationNames = loadLocationStructureExcelResult.UniqueLocationNames;

                var uniqueEndorserEmails = loadLocationStructureExcelResult.UniqueEndorserEmailAddresses;
                var uniqueLocationTypeNames = loadLocationStructureExcelResult.UniqueLocationTypeNames;

                if (uniqueLocationTypeNames == null)
                    uniqueLocationTypeNames = new HashSet<string>();
                uniqueLocationTypeNames.Add(Constant.LocationType.Root);

                var loadedLocations = new List<MDLocation>();
                var addedLocations = new List<MDLocation>();
                var loadedEndorsers = new List<ApplicationUser>();
                var loadedLocationTypes = new List<MDLocationType>();


                // Find all existing location.
                using (var dbContext = new PetronasDbContext())
                using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null))
                {
                    // Find root location.
                    var rootLocation = await unitOfWork.MDLocationRepository
                        .GetQuery(mdLocation =>
                            mdLocation.MDEnterpriseId == selectedOpuId && mdLocation.LocationParentId == null)
                        .FirstOrDefaultAsync();

                    // Find the current selected enterprise.
                    var rootEnterprise = await unitOfWork.MDEnterpriseRepository
                        .GetQuery(mdEnterprise => mdEnterprise.Id == selectedOpuId)
                        .FirstOrDefaultAsync();

                    if (uniqueLocationNames.Count > 0)
                    {
                        loadedLocations = await unitOfWork.MDLocationRepository.GetQuery(location =>
                                loadLocationStructureExcelResult
                                    .UniqueLocationNames.Contains(location.Name) &&
                                location.MDEnterpriseId == selectedOpuId)
                            .ToListAsync();
                    }

                    //if (uniqueEndorserEmails != null && uniqueEndorserEmails.Count > 0)
                    //{
                    //    loadedEndorsers = await unitOfWork.UserRepository.GetQuery(endorser => loadLocationStructureExcelResult
                    //            .UniqueEndorserEmailAddresses
                    //            .Contains(endorser.Email))
                    //        .ToListAsync();
                    //}

                    if (uniqueLocationTypeNames.Count > 0)
                    {
                        loadedLocationTypes = await unitOfWork.MDLocationTypeRepository.GetQuery(locationType =>
                                uniqueLocationTypeNames.Contains(locationType.Name))
                            .ToListAsync();
                    }


                    // Find root location type.
                    var rootLocationType =
                        loadedLocationTypes.FirstOrDefault(x => x.Name == Constant.LocationType.Root);

                    if (rootEnterprise == null)
                        throw new Exception($"No enterprise whose id is {selectedOpuId} is not found");

                    // Root location it not found.
                    if (rootLocation == null)
                    {

                        // There is not location type.
                        if (rootLocationType == null)
                            throw new Exception($"No root location type is found");

                        var mdParentLocation = new MDLocation();
                        mdParentLocation.Name = !string.IsNullOrWhiteSpace(rootEnterprise.AcronymName)
                            ? rootEnterprise.AcronymName
                            : rootEnterprise.Name;
                        mdParentLocation.Order = 0;
                        mdParentLocation.MDEnterpriseId = selectedOpuId;
                        mdParentLocation.LocationParentId = null;
                        mdParentLocation.IsActive = true;
                        mdParentLocation.IsDeleted = false;
                        mdParentLocation.LocationTypeId = rootLocationType.Id;

                        unitOfWork.MDLocationRepository.Add(mdParentLocation);
                        rootLocation = mdParentLocation;
                    }


                    var lstEndorserEmails = locationRows.Where(t => t.EndorserEmailAddresses != null)
                        .SelectMany(t => t.EndorserEmailAddresses).Distinct().ToList();

                    var loadedUsers = unitOfWork.UserRepository.GetQuery(t => lstEndorserEmails.Contains(t.Email))
                        .ToList();

                    // Add endorser role 
                    var endorserRole =
                        unitOfWork.RoleRepository.GetQuery(t => t.Name == Constant.UserRole.UAUCEndorser)
                            .FirstOrDefault();
                    if (endorserRole != null)
                    {
                        var userHadRoleIds = loadedUsers.Where(t => t.Roles.Any(r => r.RoleId == endorserRole.Id))
                            .Select(t => t.Id).ToList();
                        foreach (var user in loadedUsers)
                        {
                            if (!userHadRoleIds.Contains(user.Id))
                            {
                                UserHelper.AddUserRoleForImportLocation(unitOfWork, user, endorserRole.Id);
                            }
                        }
                    }

                    // Add resumption authority role 
                    var resumptionAuthorityRole =
                        unitOfWork.RoleRepository.GetQuery(t => t.Name == Constant.UserRole.UAUCResumptionAuthority)
                            .FirstOrDefault();
                    if (resumptionAuthorityRole != null)
                    {
                        var userHadRoleIds = loadedUsers.Where(t => t.Roles.Any(r => r.RoleId == resumptionAuthorityRole.Id))
                            .Select(t => t.Id).ToList();
                        foreach (var user in loadedUsers)
                        {
                            if (!userHadRoleIds.Contains(user.Id))
                            {
                                UserHelper.AddUserRoleForImportLocation(unitOfWork, user, resumptionAuthorityRole.Id);
                            }
                        }
                    }

                    // Add user mapping enterprise 
                    var currentEnterprise = unitOfWork.MDEnterpriseRepository.GetById(selectedOpuId);

                    var userInEnterpriseIds = loadedUsers
                        .Where(t => t.MDEnterpriseUserMappings.Any(m => m.MDEnterpriseId == selectedOpuId))
                        .Select(t => t.Id).ToList();

                    foreach (var user in loadedUsers)
                    {
                        if (!userInEnterpriseIds.Contains(user.Id))
                        {
                            var entity = new MDEnterpriseUserMapping()
                            {
                                UserId = user.Id,
                                MDEnterpriseId = selectedOpuId,
                                IsActive = true,
                            };
                            unitOfWork.MDEnterpriseUserMappingRepository.Add(entity);
                        }
                    }

                    // Go through every row to check the duplicate in database.
                    foreach (var location in locationRows)
                    {
                        Guid? parentLocationId = null;
                        Guid? childLocationId = null;

                        // Whether any new record has been added or not.
                        // If this value is true, duplicate validation will be skipped.
                        var hasRecordAdded = false;

                        // Location type is not found.
                        var locationTypeId = loadedLocationTypes.FirstOrDefault(x =>
                            x.Name.Equals(location.Type, StringComparison.InvariantCultureIgnoreCase))?.Id;

                        if (locationTypeId == null)
                        {
                            AddValidationSummaryIntoExcelFile(location.Row, "Location type is not found.");
                            errorsCounter++;
                            continue;
                        }

                        // Parent location is specified.
                        if (!string.IsNullOrWhiteSpace(location.ParentLocationName))
                        {
                            parentLocationId = loadedLocations.FirstOrDefault(x =>
                                    x.Name.Equals(location.ParentLocationName,
                                        StringComparison.InvariantCultureIgnoreCase))
                                ?.Id;

                            if (parentLocationId == null)
                            {
                                parentLocationId = addedLocations.FirstOrDefault(x =>
                                        x.Name.Equals(location.ParentLocationName,
                                            StringComparison.InvariantCultureIgnoreCase))
                                    ?.Id;
                            }

                            // Parent location is not found. Add a new one.
                            if (parentLocationId == null)
                            {
                                var mdParentLocation = new MDLocation();
                                mdParentLocation.Name = location.ParentLocationName;
                                mdParentLocation.Order = 0;
                                mdParentLocation.MDEnterpriseId = selectedOpuId;
                                mdParentLocation.LocationParentId = rootLocation.Id;
                                mdParentLocation.IsActive = true;
                                mdParentLocation.IsDeleted = false;
                                mdParentLocation.LocationTypeId = locationTypeId.Value;

                                unitOfWork.MDLocationRepository.Add(mdParentLocation);
                                parentLocationId = mdParentLocation.Id;
                                addedLocations.Add(mdParentLocation);
                                hasRecordAdded = true;
                            }

                            if (string.IsNullOrWhiteSpace(location.ChildLocationName) &&
                                location.EndorserEmailAddresses != null)
                            {
                                var users = loadedUsers
                                    .Where(x => location.EndorserEmailAddresses.Contains(x.Email)).ToList();

                                int countAddRGP = 0;
                                Guid mdRoleGroupPropertyEndorserId = Guid.NewGuid();

                                var roleGroupPropertyEndorser = new Model.Entities.MDRoleGroupProperty
                                {
                                    Id = mdRoleGroupPropertyEndorserId,
                                    Name = currentEnterprise.Name + "_" + location.ParentLocationName + "_" + Constant.UserRole.UAUCEndorser,
                                    Description = currentEnterprise.Name + "_" + location.ParentLocationName + "_" + Constant.UserRole.UAUCEndorser,
                                    RoleId = endorserRole.Id,
                                    MDEnterpriseId = selectedOpuId,
                                    MDLocationId = parentLocationId.Value,
                                    IsActive = true,
                                };

                                var mdResumptionAuthorityRoleGroupPropertyId = Guid.NewGuid();
                                var roleGroupPropertyResumptionAuthority = new Model.Entities.MDRoleGroupProperty
                                {
                                    Id = mdResumptionAuthorityRoleGroupPropertyId,
                                    Name = currentEnterprise.Name + "_" + location.ParentLocationName + "_" + Constant.UserRole.UAUCResumptionAuthority,
                                    Description = currentEnterprise.Name + "_" + location.ParentLocationName + "_" + Constant.UserRole.UAUCResumptionAuthority,
                                    RoleId = resumptionAuthorityRole.Id,
                                    MDEnterpriseId = selectedOpuId,
                                    MDLocationId = parentLocationId.Value,
                                    IsActive = true,
                                };

                                unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroupPropertyEndorser);
                                unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroupPropertyResumptionAuthority);

                                foreach (var user in users)
                                {
                                    //if (user.Roles.Any())
                                    //{
                                    //    var roles = user.Roles.Select(c => c.Role.Name);
                                    //    if (!roles.Contains(Constant.UserRole.UAUCEndorser))
                                    //    {
                                    //        await UserHelper.AddUserRole(unitOfWork, user.Id,
                                    //            Constant.UserRole.UAUCEndorser);
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    await UserHelper.AddUserRole(unitOfWork, user.Id,
                                    //        Constant.UserRole.UAUCEndorser);
                                    //}


                                    //await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, selectedOpuId);
                                    //if (countAddRGP == 0)
                                    //{
                                    //    if (user.UserName.ToLower() != "petronas\\")
                                    //    {
                                    //        mdRoleGroupPropertyId =
                                    //            await UserHelper.AddRoleGroupPropertyUserMappingLocationOnlyImport(
                                    //                unitOfWork,
                                    //                Constant.UserRole.UAUCEndorser, user.Id, selectedOpuId,
                                    //                parentLocationId.Value, location.ParentLocationName);
                                    //    }

                                    //}
                                    //else
                                    //{
                                    if (user.UserName.ToLower() != "searah\\")
                                    {
                                        await UserHelper.AddRoleGroupPropertyUserMappingLocationHasRGPOnlyImport(
                                            unitOfWork, user.Id, mdRoleGroupPropertyEndorserId);

                                        await UserHelper.AddRoleGroupPropertyUserMappingLocationHasRGPOnlyImport(
                                            unitOfWork, user.Id, mdResumptionAuthorityRoleGroupPropertyId);
                                    }

                                    //}

                                    countAddRGP++;
                                }
                            }
                        }
                        else
                        {
                            parentLocationId = rootLocation.Id;
                        }

                        // Child location is specified.
                        if (!string.IsNullOrWhiteSpace(location.ChildLocationName))
                        {
                            var childLocation =
                                loadedLocations.FirstOrDefault(t => t.Name == location.ChildLocationName);
                            if (childLocation != null)
                            {
                                childLocation.LocationParentId = parentLocationId;
                                unitOfWork.MDLocationRepository.UpdateWithoutLog(childLocation);
                                continue;
                            }
                            childLocationId = loadedLocations.FirstOrDefault(x =>
                                    x.Name.Equals(location.ChildLocationName,
                                        StringComparison.InvariantCultureIgnoreCase))
                                ?.Id;

                            var endorserEmailAddresses = location.EndorserEmailAddresses;
                            if (endorserEmailAddresses != null && endorserEmailAddresses.Length > 0)
                            {
                                // Endorsers are specified. Find non-existing endorsers.

                                //var missingEndorsers = loadedEndorsers
                                //    .Where(loadedEndorser => !endorserEmailAddresses.Contains(loadedEndorser.Email))
                                //    .ToList();



                                loadedEndorsers = loadedUsers.Where(endorser => location
                                        .EndorserEmailAddresses
                                        .Contains(endorser.Email))
                                    .ToList();

                                var excelEmail = endorserEmailAddresses;
                                var dbEmail = loadedEndorsers.Select(c => c.Email).ToList();

                                var missingEndorsers = excelEmail.ToList();

                                if (dbEmail.Any())
                                {
                                    missingEndorsers = excelEmail.Except(dbEmail).ToList();
                                }

                                if (missingEndorsers.Any())
                                {
                                    AddValidationSummaryIntoExcelFile(location.Row,
                                        $"Endorsers: {string.Join(",", missingEndorsers)} are not available. Please verify.");
                                    errorsCounter++;
                                    continue;
                                }
                            }

                            if (childLocationId == null)
                            {
                                childLocationId = addedLocations.FirstOrDefault(x =>
                                        x.Name.Equals(location.ChildLocationName,
                                            StringComparison.InvariantCultureIgnoreCase))
                                    ?.Id;
                            }

                            if (childLocationId == null)
                            {
                                var mdChildLocation = new MDLocation
                                {
                                    Name = location.ChildLocationName,
                                    Order = 0,
                                    MDEnterpriseId = selectedOpuId,
                                    LocationParentId = parentLocationId.Value,
                                    IsActive = true,
                                    IsDeleted = false,
                                    LocationTypeId = locationTypeId.Value
                                };

                                unitOfWork.MDLocationRepository.Add(mdChildLocation);
                                childLocationId = mdChildLocation.Id;

                                if (location.EndorserEmailAddresses != null)
                                {
                                    var users = loadedUsers.Where(x => location.EndorserEmailAddresses.Contains(x.Email)).ToList();

                                    var mdRoleGroupPropertyEndorserId = Guid.NewGuid();

                                    var roleGroupPropertyEndorser = new Model.Entities.MDRoleGroupProperty
                                    {
                                        Id = mdRoleGroupPropertyEndorserId,
                                        Name = currentEnterprise.Name + "_" + location.ChildLocationName + "_" + Constant.UserRole.UAUCEndorser,
                                        Description = currentEnterprise.Name + "_" + location.ChildLocationName + "_" + Constant.UserRole.UAUCEndorser,
                                        RoleId = endorserRole.Id,
                                        MDEnterpriseId = selectedOpuId,
                                        MDLocationId = childLocationId.Value,
                                        IsActive = true,
                                    };

                                    var mdResumptionAuthorityRoleGroupPropertyId = Guid.NewGuid();
                                    var roleGroupPropertyResumptionAuthority = new Model.Entities.MDRoleGroupProperty
                                    {
                                        Id = mdResumptionAuthorityRoleGroupPropertyId,
                                        Name = currentEnterprise.Name + "_" + location.ChildLocationName + "_" + Constant.UserRole.UAUCResumptionAuthority,
                                        Description = currentEnterprise.Name + "_" + location.ChildLocationName + "_" + Constant.UserRole.UAUCResumptionAuthority,
                                        RoleId = resumptionAuthorityRole.Id,
                                        MDEnterpriseId = selectedOpuId,
                                        MDLocationId = childLocationId.Value,
                                        IsActive = true,
                                    };

                                    unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroupPropertyEndorser);
                                    unitOfWork.MDRoleGroupPropertyRepository.Add(roleGroupPropertyResumptionAuthority);

                                    foreach (var user in users)
                                    {
                                        //if (user.Roles.Any())
                                        //{
                                        //    var roles = user.Roles.Select(c => c.Role.Name);
                                        //    if (!roles.Contains(Constant.UserRole.UAUCEndorser))
                                        //    {
                                        //        await UserHelper.AddUserRole(unitOfWork, user.Id,
                                        //            Constant.UserRole.UAUCEndorser);
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    await UserHelper.AddUserRole(unitOfWork, user.Id,
                                        //        Constant.UserRole.UAUCEndorser);
                                        //}


                                        //await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, selectedOpuId);
                                        //if (countAddRGP == 0)
                                        //{
                                        //    if (user.UserName.ToLower() != "petronas\\")
                                        //    {
                                        //        mdRoleGroupPropertyId =
                                        //            await UserHelper.AddRoleGroupPropertyUserMappingLocationOnlyImport(
                                        //                unitOfWork,
                                        //                Constant.UserRole.UAUCEndorser, user.Id, selectedOpuId,
                                        //                mdChildLocation.Id, mdChildLocation.Name);
                                        //    }

                                        //}
                                        //else
                                        //{
                                        var entityEndorser = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                                        {
                                            UserId = user.Id,
                                            RoleGroupPropertyId = mdRoleGroupPropertyEndorserId,
                                            IsActive = true,
                                        };
                                        unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entityEndorser);

                                        var entityResumptionAuthority = new Petronas.Model.Entities.RoleGroupPropertyUserMapping()
                                        {
                                            UserId = user.Id,
                                            RoleGroupPropertyId = mdResumptionAuthorityRoleGroupPropertyId,
                                            IsActive = true,
                                        };
                                        unitOfWork.RoleGroupPropertyUserMappingRepository.AddWithoutLog(entityResumptionAuthority);


                                        //}

                                    }
                                }

                                mdChildLocation.IsProcessArea = location.IsProcessArea;

                                // Add new record to loaded locations.
                                addedLocations.Add(mdChildLocation);
                                hasRecordAdded = true;
                            }

                        }



                        // No record has been added. That means everything is from database.
                        // Duplicate validation should be done.
                        if (!hasRecordAdded)
                        {
                            IEnumerable<MDLocation> duplicatedLocations = new List<MDLocation>();

                            if (parentLocationId != null && childLocationId != null)
                            {
                                duplicatedLocations =
                                    loadedLocations.Where(loadedLocation =>
                                        loadedLocation.LocationParentId == parentLocationId &&
                                        loadedLocation.Id == childLocationId);
                            }
                            else if (parentLocationId != null)
                            {
                                duplicatedLocations =
                                    loadedLocations.Where(loadedLocation => loadedLocation.Id == parentLocationId);
                            }

                            if (duplicatedLocations.Any())
                            {
                                AddValidationSummaryIntoExcelFile(location.Row, "Record is duplicated.");
                                errorsCounter++;
                            }
                        }
                    }

                    if (errorsCounter > 0)
                    {
                        await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                            TemplateProgresses.Failed,
                            "Validation hasn't been passed.");

                        return;
                    }

                    try
                    {
                        await unitOfWork.SaveChangesAsync();
                        await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                            TemplateProgresses.Successful, null, locationRows.Count);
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
                    }

                }

            }
            catch (Exception exception)
            {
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
            }
        }

        /// <summary>
        /// Load checklist rows from excel template file.
        /// </summary>
        /// <param name="xlWorkbook"></param>
        /// <param name="errorsCounter"></param>
        /// <returns></returns>
        protected virtual (List<LocationStructureRowModel> LocationStructureRows, HashSet<string> UniqueLocationNames,
            HashSet<string> UniqueEndorserEmailAddresses,
            HashSet<string> UniqueLocationTypeNames) LoadLocationStructureRows(XLWorkbook xlWorkbook, ref int errorsCounter)
        {
            // Get checklist template sheet.
            var locationStructureWorkSheet = xlWorkbook.Worksheet(LocationStructureImportTemplateSheetNameConstants.LocationStructure);

            // Get all template rows.
            var rows = locationStructureWorkSheet.Rows();

            // List of checklist rows.
            var locations = new List<LocationStructureRowModel>();
            var uniqueLocationNames = new HashSet<string>();
            var uniqueEndorserEmailAddresses = new HashSet<string>();
            var uniqueLocationTypes = new HashSet<string>();

            var isFirstRow = true;

            foreach (var row in rows)
            {
                if (isFirstRow)
                {
                    isFirstRow = false;
                    continue;
                }

                var parentLocationName = row.Cell((int)LocationStructureImportTemplateCells.ParentLocation)?.Value?.ToString();
                var childLocationName = row.Cell((int)LocationStructureImportTemplateCells.ChildLocation)?.Value?.ToString();
                var type = row.Cell((int)LocationStructureImportTemplateCells.LocationType)?.Value?.ToString();
                var unparsedEndorserEmailAddress = row.Cell((int)LocationStructureImportTemplateCells.EndorserEmailAddress)?.Value?.ToString();
                var isProcessArea = row.Cell((int)LocationStructureImportTemplateCells.IsProcessArea)?.Value?.ToString();

                // Both parent and child are empty.
                if (string.IsNullOrWhiteSpace(parentLocationName) && string.IsNullOrWhiteSpace(childLocationName))
                {
                    AddValidationSummaryIntoExcelFile(row, "Both parent and child are empty. This record will be skipped.");
                    continue;
                }

                // Parent checklist is empty.
                if (string.IsNullOrWhiteSpace(parentLocationName))
                {
                    AddValidationSummaryIntoExcelFile(row, "Parent location name is empty.");
                    errorsCounter++;
                    continue;
                }

                // Type is empty.
                if (string.IsNullOrWhiteSpace(type))
                {
                    AddValidationSummaryIntoExcelFile(row, "Type cannot be empty");
                    errorsCounter++;
                    continue;
                }

                var locationStructureRow = new LocationStructureRowModel();
                locationStructureRow.ParentLocationName = parentLocationName;
                locationStructureRow.ChildLocationName = childLocationName;
                locationStructureRow.Type = type;
                locationStructureRow.Row = row;

                if (string.IsNullOrEmpty(isProcessArea))
                {
                    locationStructureRow.IsProcessArea = null;
                }
                else
                {
                    locationStructureRow.IsProcessArea = "yes".Equals(isProcessArea, StringComparison.InvariantCultureIgnoreCase);
                }

                if (!string.IsNullOrWhiteSpace(unparsedEndorserEmailAddress))
                {
                    var endorserEmailAddresses = unparsedEndorserEmailAddress.Split(';');
                    locationStructureRow.EndorserEmailAddresses = endorserEmailAddresses;

                    if (endorserEmailAddresses.Length > 0)
                    {
                        foreach (var endorserEmailAddress in endorserEmailAddresses)
                            uniqueEndorserEmailAddresses.Add(endorserEmailAddress);
                    }
                }

                // Update the validation passed status.
                AddValidationSummaryIntoExcelFile(locationStructureRow.Row, "Validation has been passed.");

                locations.Add(locationStructureRow);

                uniqueLocationNames.Add(parentLocationName);
                uniqueLocationNames.Add(childLocationName);
                uniqueLocationTypes.Add(type);
            }

            return (locations, uniqueLocationNames, uniqueEndorserEmailAddresses, uniqueLocationTypes);
        }

        /// <summary>
        /// Add validation summary into excel file.
        /// </summary>
        /// <param name="row"></param>
        /// <param name="message"></param>
        protected virtual void AddValidationSummaryIntoExcelFile(IXLRow row, string message)
        {
            row.Cell((int)LocationStructureImportTemplateCells.ValidationSummary)
                .SetValue(message);
        }

        #endregion
    }
}