using ClosedXML.Excel;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Petronas.Model.Entities;
using Petronas.Model.Enums;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Jobs.Implementations
{
    public class ImportChecklistJob : ImportJobBase, IImportChecklistTemplateJob
    {
        #region Properties

        private readonly ILogger _logger;

        #endregion

        #region Constructor

        public ImportChecklistJob()
        {
            _logger = Log.Logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <param name="importTemplateUploadHistoryId"></param>
        /// <param name="selectedOpuId"></param>
        /// <returns></returns>
        public virtual async Task ImportChecklistAsync(Guid importTemplateUploadHistoryId, Guid selectedOpuId)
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
                    // Read contractors from template files.
                    try
                    {
                        await HandleChecklistsImportAsync(importTemplateUploadHistory.Id, workbook, uploadedExcelStream,
                            selectedOpuId);
                    }
                    catch (Exception exception)
                    {
                        _logger.Error(exception, exception.Message);
                    }
                }
            }
        }

        /// <summary>
        ///     Handle contractor import operation.
        /// </summary>
        /// <returns></returns>
        protected virtual async Task HandleChecklistsImportAsync(
            Guid importTemplateUploadHistoryId, XLWorkbook xlWorkbook, MemoryStream xlStream, Guid selectedOpuId)
        {
            // Mark the template file as processing.
            await UpdateImportHistoryAsync(importTemplateUploadHistoryId, null, TemplateProgresses.Processing);

            // Total errors that template has.
            var errorsCounter = 0;

            // Get checklist rows collection.
            var loadChecklistRowsResult = LoadChecklistRows(xlWorkbook, ref errorsCounter);

            // Quick validation has been done with some errors.
            // Report and terminate the operation.
            if (errorsCounter > 0)
            {
                await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook, TemplateProgresses.Failed, "Validation hasn't passed.");
                return;
            }

            try
            {
                using (var dbContext = new PetronasDbContext())
                using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null))
                {
                    var listParentAdded = new List<ChecklistRowModel>();
                    var listChildAdded = new List<ChecklistRowModel>();

                    var srachCheckList = await GetCheckListByOpu(unitOfWork, selectedOpuId);

                    foreach (var checklistRow in loadChecklistRowsResult.Checklists)
                    {

                        var parentChecklist = srachCheckList
                            .FirstOrDefault(c => c.Name == checklistRow.ChecklistParentName && c.Type == checklistRow.Type);

                        var parentChecklistadded = listParentAdded
                            .FirstOrDefault(c => c.ChecklistParentName == checklistRow.ChecklistParentName && c.Type == checklistRow.Type);

                        if (parentChecklist == null && parentChecklistadded == null)
                        {
                            // add parent
                            var checklist = new MDCheckList();
                            checklist.Name = checklistRow.ChecklistParentName;
                            checklist.Description = checklistRow.ChecklistParentName;
                            checklist.IsActive = true;
                            checklist.IsDeleted = false;
                            checklist.Type = checklistRow.Type;
                            checklist.MDEnterpriseId = selectedOpuId;
                            checklist.ParentId = null;
                            unitOfWork.MDCheckListRepository.Add(checklist);

                            var checklistEnterpriseMapping = new MDCheckListEnterpriseMapping();
                            checklistEnterpriseMapping.Name = checklist.Name;
                            checklistEnterpriseMapping.MDEnterpriseId = selectedOpuId;
                            checklistEnterpriseMapping.CheckListId = checklist.Id;
                            checklistEnterpriseMapping.IsActive = true;
                            checklistEnterpriseMapping.IsDeleted = false;
                            checklistEnterpriseMapping.Action = Constant.ChecklistMappingAction.Add;
                            unitOfWork.MDCheckListEnterpriseMapping.Add(checklistEnterpriseMapping);

                            // added parent checklist
                            checklistRow.ParentId = checklist.Id;
                            listParentAdded.Add(checklistRow);

                            //add child
                            var chidChecklist = new MDCheckList();
                            chidChecklist.Name = checklistRow.ChecklistName;
                            chidChecklist.Description = checklistRow.ChecklistName;
                            chidChecklist.IsActive = true;
                            chidChecklist.IsDeleted = false;
                            chidChecklist.Type = checklistRow.Type;
                            chidChecklist.MDEnterpriseId = selectedOpuId;
                            chidChecklist.ParentId = checklist.Id;
                            unitOfWork.MDCheckListRepository.Add(chidChecklist);

                            var childChecklistEnterpriseMapping = new MDCheckListEnterpriseMapping();
                            childChecklistEnterpriseMapping.Name = chidChecklist.Name;
                            childChecklistEnterpriseMapping.MDEnterpriseId = selectedOpuId;
                            childChecklistEnterpriseMapping.CheckListId = chidChecklist.Id;
                            childChecklistEnterpriseMapping.IsActive = true;
                            childChecklistEnterpriseMapping.IsDeleted = false;
                            childChecklistEnterpriseMapping.Action = Constant.ChecklistMappingAction.Add;
                            unitOfWork.MDCheckListEnterpriseMapping.Add(childChecklistEnterpriseMapping);

                            // added child checklist
                            checklistRow.ChildId = chidChecklist.Id;
                            listChildAdded.Add(checklistRow);

                        }
                        else
                        {
                            if (parentChecklist != null)
                            {
                                var srachChildCheckList = await GetChildCheckListByOpu(unitOfWork, parentChecklist.Id, selectedOpuId);
                                var childChecklist = srachChildCheckList
                               .FirstOrDefault(c => c.Name == checklistRow.ChecklistName && c.Type == checklistRow.Type);

                                var childChecklistadded = listChildAdded
                                 .FirstOrDefault(c => c.ChecklistName == checklistRow.ChecklistName && c.Type == checklistRow.Type);

                                if (childChecklist == null && childChecklistadded == null)
                                {
                                    //add child
                                    var chidChecklist = new MDCheckList();
                                    chidChecklist.Name = checklistRow.ChecklistName;
                                    chidChecklist.Description = checklistRow.ChecklistName;
                                    chidChecklist.IsActive = true;
                                    chidChecklist.IsDeleted = false;
                                    chidChecklist.Type = checklistRow.Type;
                                    chidChecklist.MDEnterpriseId = selectedOpuId;
                                    chidChecklist.ParentId = parentChecklist.Id;
                                    unitOfWork.MDCheckListRepository.Add(chidChecklist);

                                    var childChecklistEnterpriseMapping = new MDCheckListEnterpriseMapping();
                                    childChecklistEnterpriseMapping.Name = chidChecklist.Name;
                                    childChecklistEnterpriseMapping.MDEnterpriseId = selectedOpuId;
                                    childChecklistEnterpriseMapping.CheckListId = chidChecklist.Id;
                                    childChecklistEnterpriseMapping.IsActive = true;
                                    childChecklistEnterpriseMapping.IsDeleted = false;
                                    childChecklistEnterpriseMapping.Action = Constant.ChecklistMappingAction.Add;
                                    unitOfWork.MDCheckListEnterpriseMapping.Add(childChecklistEnterpriseMapping);

                                    // added child checklist
                                    checklistRow.ChildId = chidChecklist.Id;
                                    listChildAdded.Add(checklistRow);
                                }
                                else
                                {
                                    AddValidationSummaryIntoExcelFile(checklistRow.Row, "Record is duplicated");
                                    errorsCounter++;
                                    continue;
                                }
                            }
                            else
                            {
                                var childChecklistadded = listChildAdded
                                 .FirstOrDefault(c => c.ChecklistName == checklistRow.ChecklistName && c.Type == checklistRow.Type);
                                if (childChecklistadded == null)
                                {
                                    //add child
                                    var chidChecklist = new MDCheckList();
                                    chidChecklist.Name = checklistRow.ChecklistName;
                                    chidChecklist.Description = checklistRow.ChecklistName;
                                    chidChecklist.IsActive = true;
                                    chidChecklist.IsDeleted = false;
                                    chidChecklist.Type = checklistRow.Type;
                                    chidChecklist.MDEnterpriseId = selectedOpuId;
                                    chidChecklist.ParentId = parentChecklistadded.ParentId;
                                    unitOfWork.MDCheckListRepository.Add(chidChecklist);

                                    var childChecklistEnterpriseMapping = new MDCheckListEnterpriseMapping();
                                    childChecklistEnterpriseMapping.Name = chidChecklist.Name;
                                    childChecklistEnterpriseMapping.MDEnterpriseId = selectedOpuId;
                                    childChecklistEnterpriseMapping.CheckListId = chidChecklist.Id;
                                    childChecklistEnterpriseMapping.IsActive = true;
                                    childChecklistEnterpriseMapping.IsDeleted = false;
                                    childChecklistEnterpriseMapping.Action = Constant.ChecklistMappingAction.Add;
                                    unitOfWork.MDCheckListEnterpriseMapping.Add(childChecklistEnterpriseMapping);

                                    // added child checklist
                                    checklistRow.ChildId = chidChecklist.Id;
                                    listChildAdded.Add(checklistRow);
                                }
                                else
                                {
                                    AddValidationSummaryIntoExcelFile(checklistRow.Row, "Record is duplicated");
                                    errorsCounter++;
                                    continue;
                                }

                            }



                        }

                    }

                    if (errorsCounter < 1)
                    {
                        await unitOfWork.SaveChangesAsync();
                        // Mark the file to be completed.
                        await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook,
                            TemplateProgresses.Successful, null, loadChecklistRowsResult.Checklists.Count());
                    }
                    else
                    {
                        await UpdateImportHistoryAsync(importTemplateUploadHistoryId, xlWorkbook, TemplateProgresses.Failed, "Validation hasn't passed.");
                    }
                }
            }
            catch (Exception exception)
            {
                await UpdateImportHistoryAsync(importTemplateUploadHistoryId, null, TemplateProgresses.Failed,
                    exception.Message);
            }


        }

        private async Task<List<CheckListViewModel>> GetChildCheckListByOpu(IPetronasUnitOfWork unitOfWork, Guid parentId, Guid selectedOpuId)
        {
            var query = unitOfWork.MDCheckListRepository.GetQuery(true).Where(x => x.ParentId == parentId && x.ParentId != Guid.Empty);

            var lstCheckListByEnterprise = await UaucReportCheckListHelper.GetCheckListByEnterprise(unitOfWork, null, query, selectedOpuId, true);

            return lstCheckListByEnterprise.ToList();
        }

        private async Task<List<CheckListViewModel>> GetCheckListByOpu(IPetronasUnitOfWork unitOfWork, Guid selectedOpuId)
        {
            var queryCheckLists = unitOfWork.MDCheckListRepository.GetQuery(true).Where(x => !x.ParentId.HasValue);

            var lstCheckListByEnterprise = await UaucReportCheckListHelper.GetCheckListByEnterprise(unitOfWork, null, queryCheckLists, selectedOpuId, true);

            return lstCheckListByEnterprise.ToList();

        }

        /// <summary>
        /// Load checklist rows from excel template file.
        /// </summary>
        /// <param name="xlWorkbook"></param>
        /// <param name="errorsCounter"></param>
        /// <returns></returns>
        protected virtual (List<string> UniqueChecklistNames, List<ChecklistRowModel> Checklists) LoadChecklistRows(XLWorkbook xlWorkbook, ref int errorsCounter)
        {
            // Get checklist template sheet.
            var checklistSheet = xlWorkbook.Worksheet(ChecklistImportTemplateSheetNameConstant.Checklist);

            // Get all template rows.
            var rows = checklistSheet.Rows();

            // List of checklist rows.
            var checklists = new List<ChecklistRowModel>();
            var uniqueChecklistNames = new HashSet<string>();

            var isFirstRow = true;

            foreach (var row in rows)
            {
                if (isFirstRow)
                {
                    isFirstRow = false;
                    continue;
                }

                var checklistParentName = row.Cell((int)ChecklistImportTemplateCells.ChecklistParentName)?.Value?.ToString().Trim();
                var checklistName = row.Cell((int)ChecklistImportTemplateCells.ChecklistChildName)?.Value?.ToString().Trim();
                var type = row.Cell((int)ChecklistImportTemplateCells.Type)?.Value?.ToString().Trim();
                var checklistRow = new ChecklistRowModel();

                // Both parent and child are empty.
                if (string.IsNullOrWhiteSpace(checklistParentName) && string.IsNullOrWhiteSpace(checklistName))
                {
                    AddValidationSummaryIntoExcelFile(row, "Both parent and child are empty. This record will be skipped.");
                    continue;
                }

                // Parent checklist is empty.
                if (string.IsNullOrWhiteSpace(checklistParentName))
                {
                    AddValidationSummaryIntoExcelFile(row, "Parent checklist name is empty.");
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

                // Check duplicate in excel template
                for (int rowId = 2; rowId <= rows.Count(); rowId++)
                {
                    var parentCellListValue = checklistSheet.Cell($"A{rowId}").Value.ToString();
                    var childCellValue = checklistSheet.Cell($"B{rowId}").Value.ToString();
                    var typeCellValue = checklistSheet.Cell($"C{rowId}").Value.ToString();

                    if (row.RowNumber() != rowId
                        && parentCellListValue.Equals(checklistParentName, StringComparison.InvariantCultureIgnoreCase)
                        && childCellValue.Equals(checklistName, StringComparison.InvariantCultureIgnoreCase)
                        && typeCellValue.Equals(type, StringComparison.InvariantCultureIgnoreCase)
                        )
                    {
                        row.Cell((int)ChecklistImportTemplateCells.ValidationSummary)
                            .SetValue($"This checklist is duplicated with row {rowId}.");
                        errorsCounter++;
                        checklistRow.IsHasError = true;
                    }

                    if (checklistRow.IsHasError) continue;
                }
                if (checklistRow.IsHasError) continue;

                checklistRow.ChecklistParentName = checklistParentName;
                checklistRow.ChecklistName = checklistName;
                checklistRow.Type = type;
                checklistRow.Row = row;

                // Update the validation passed status.
                AddValidationSummaryIntoExcelFile(checklistRow.Row, "Validation has been passed.");

                checklists.Add(checklistRow);

                uniqueChecklistNames.Add(checklistParentName);
                uniqueChecklistNames.Add(checklistName);
            }

            return (uniqueChecklistNames.ToList(), checklists);
        }

        /// <summary>
        /// Add validation summary into excel file.
        /// </summary>
        /// <param name="row"></param>
        /// <param name="message"></param>
        protected virtual void AddValidationSummaryIntoExcelFile(IXLRow row, string message)
        {
            row.Cell((int)ChecklistImportTemplateCells.ValidationSummary)
                .SetValue(message);
        }

        #endregion
    }
}