using Autofac;
using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.ViewModel.ImportTemplates;
using Petronas.Model.Enums;
using System;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    internal class DownloadSampleTemplateCommandHandler : BaseHandler,
        ICommandHandler<DownloadSampleImportTemplateCommand, DownloadImportTemplateResultViewModel>
    {
        #region Constructor

        public DownloadSampleTemplateCommandHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// Execute command asynchronously.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DownloadImportTemplateResultViewModel> ExecuteAsync(DownloadSampleImportTemplateCommand request)
        {
            // Get template file location.
            string sampleTemplateRelativePath = null;

            switch (request.Category)
            {
                case ImportTemplateCategories.User:
                    sampleTemplateRelativePath = ConfigurationManager.AppSettings.Get(Constant.Configuration.UserImportTemplatePath);
                    break;

                case ImportTemplateCategories.Checklist:
                    sampleTemplateRelativePath =
                        ConfigurationManager.AppSettings.Get(Constant.Configuration.ChecklistTemplatePath);
                    break;

                case ImportTemplateCategories.LocationStructure:
                    sampleTemplateRelativePath =
                        ConfigurationManager.AppSettings.Get(Constant.Configuration.LocationStructureTemplatePath);
                    break;

                default:
                    throw new Exception("Template must be valid");
            }


            if (string.IsNullOrEmpty(sampleTemplateRelativePath))
                throw new Exception("No import user template file is found");

            var importTemplateAbsoluteUrl = HttpContext.Current.Server.MapPath(sampleTemplateRelativePath);
            if (!File.Exists(importTemplateAbsoluteUrl))
                throw new Exception("No import user template file is found");

            using (var fileStream = File.OpenRead(importTemplateAbsoluteUrl))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                var bytes = memoryStream.ToArray();

                if (request.Category == ImportTemplateCategories.LocationStructure)
                    bytes = await PrepareLocationStructureTemplateAsync(memoryStream);

                if (request.Category == ImportTemplateCategories.User)
                {
                    bytes = await PrepareUserTemplateAsync(memoryStream);
                }

                if (request.Category == ImportTemplateCategories.Checklist)
                {
                    bytes = await PrepareCheckListTemplateAsync(memoryStream);
                }

                var downloadSampleTemplateResult = new DownloadImportTemplateResultViewModel();
                downloadSampleTemplateResult.Content = bytes;
                downloadSampleTemplateResult.FileName = Path.GetFileName(importTemplateAbsoluteUrl);

                return downloadSampleTemplateResult;
            }
        }

        protected virtual async Task<byte[]> PrepareLocationStructureTemplateAsync(MemoryStream memoryStream)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {
                if (!xlWorkbook.TryGetWorksheet(LocationStructureImportTemplateSheetNameConstants.LocationType,
                    out var locationTypeWorkSheet))
                {
                    locationTypeWorkSheet =
                        xlWorkbook.AddWorksheet(LocationStructureImportTemplateSheetNameConstants.LocationType);
                }

                // Get all location types from database.
                var locationTypeNames = await unitOfWork.MDLocationTypeRepository.GetQuery()
                    .Select(x => x.Name)
                    .ToListAsync();

                var rowId = 1;
                foreach (var locationTypeName in locationTypeNames)
                {
                    locationTypeWorkSheet.Cell($"A{rowId}").SetValue(locationTypeName);
                    rowId++;
                }

                var locationWorkSheet = xlWorkbook.Worksheet(LocationStructureImportTemplateSheetNameConstants.LocationStructure);
                if (locationWorkSheet == null)
                    locationWorkSheet =
                        xlWorkbook.AddWorksheet(LocationStructureImportTemplateSheetNameConstants.LocationStructure);

                var locationTypeColumnValidation = locationWorkSheet
                    .Column((int)LocationStructureImportTemplateCells.LocationType)
                    .SetDataValidation();

                locationTypeColumnValidation.AllowedValues = XLAllowedValues.List;
                locationTypeColumnValidation.InCellDropdown = true;
                locationTypeColumnValidation.List(locationTypeWorkSheet.Range($"A1", $"A{rowId}"));

                xlWorkbook.SaveAs(designatedMemoryStream);
                return designatedMemoryStream.ToArray();
            }
        }


        protected virtual async Task<byte[]> PrepareUserTemplateAsync(MemoryStream memoryStream)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {
                if (!xlWorkbook.TryGetWorksheet(UserImportTemplateSheetNameConstant.SuperiorLevel1, out var superiorWorksheet))
                {
                    xlWorkbook.AddWorksheet(UserImportTemplateSheetNameConstant.SuperiorLevel1);
                }

                if (!xlWorkbook.TryGetWorksheet(UserImportTemplateSheetNameConstant.CredentialSource, out var credentialSourceWorksheet))
                {
                    xlWorkbook.AddWorksheet(UserImportTemplateSheetNameConstant.CredentialSource);
                }

                superiorWorksheet = xlWorkbook.Worksheet(UserImportTemplateSheetNameConstant.SuperiorLevel1);
                credentialSourceWorksheet = xlWorkbook.Worksheet(UserImportTemplateSheetNameConstant.CredentialSource);
                var contractorWorksheet = xlWorkbook.Worksheet(UserImportTemplateSheetNameConstant.Contractor);
                var staffWorksheet = xlWorkbook.Worksheet(UserImportTemplateSheetNameConstant.Staff);

                var dbContext = new PetronasDbContext();
                IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null);

                // Get all usernames
                var userNames = await unitOfWork.UserRepository.GetQuery(user => string.IsNullOrEmpty(user.UserName) == false)
                    .Select(user => user.UserName).ToListAsync();

                // Get all domain name
                var domainNames = await unitOfWork.CredentialSourceRepository.GetQuery().Select(cs => cs.DomainName).ToListAsync();

                var rowSuperior = 2;
                var rowCredentialSource = 2;

                // add Username column to Superior level sheet
                foreach (var username in userNames)
                {
                    superiorWorksheet.Cell($"A{rowSuperior}").SetValue(username);
                    rowSuperior++;
                }
                // add Domain name to Credentia Source sheet
                foreach (var domainName in domainNames)
                {
                    credentialSourceWorksheet.Cell($"A{rowCredentialSource}").SetValue(domainName);
                    rowCredentialSource++;
                }

                // Contractor worksheet
                var superiorColumnContractorValidation = contractorWorksheet
                                                .Column((int)UserImportTemplateCells.SuperiorLevel1)
                                                .SetDataValidation();
                superiorColumnContractorValidation.AllowedValues = XLAllowedValues.List;
                superiorColumnContractorValidation.InCellDropdown = true;
                superiorColumnContractorValidation.List(superiorWorksheet.Range("A2", $"A{rowSuperior}"));

                var credentialSourceColumnContractorValidation = contractorWorksheet
                                                .Column((int)UserImportTemplateCells.CredentialSourceName)
                                                .SetDataValidation();
                credentialSourceColumnContractorValidation.AllowedValues = XLAllowedValues.List;
                credentialSourceColumnContractorValidation.InCellDropdown = true;
                credentialSourceColumnContractorValidation.List(credentialSourceWorksheet.Range("A2", $"A{rowCredentialSource}"));

                // Staff worksheet
                var superiorColumnStaffValidation = staffWorksheet
                                               .Column((int)UserImportTemplateCells.SuperiorLevel1)
                                               .SetDataValidation();
                superiorColumnStaffValidation.AllowedValues = XLAllowedValues.List;
                superiorColumnStaffValidation.InCellDropdown = true;
                superiorColumnStaffValidation.List(superiorWorksheet.Range("A2", $"A{rowSuperior}"));

                var credentialSourceStaffColumnValidation = staffWorksheet
                                                .Column((int)UserImportTemplateCells.CredentialSourceName)
                                                .SetDataValidation();
                credentialSourceStaffColumnValidation.AllowedValues = XLAllowedValues.List;
                credentialSourceStaffColumnValidation.InCellDropdown = true;
                credentialSourceStaffColumnValidation.List(credentialSourceWorksheet.Range("A2", $"A{rowCredentialSource}"));

                xlWorkbook.SaveAs(designatedMemoryStream);
                return designatedMemoryStream.ToArray();
            }
        }

        protected virtual async Task<byte[]> PrepareCheckListTemplateAsync(MemoryStream memoryStream)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {
                if (!xlWorkbook.TryGetWorksheet(ChecklistImportTemplateSheetNameConstant.HazardClassification, out var hazardClassificationSheet))
                {
                    xlWorkbook.AddWorksheet(ChecklistImportTemplateSheetNameConstant.HazardClassification);
                }

                hazardClassificationSheet = xlWorkbook.Worksheet(ChecklistImportTemplateSheetNameConstant.HazardClassification);
                var checkListSheet = xlWorkbook.Worksheet(ChecklistImportTemplateSheetNameConstant.Checklist);

                var typeColumnValidation = checkListSheet
                                                .Column((int)ChecklistImportTemplateCells.Type)
                                                .SetDataValidation();
                typeColumnValidation.AllowedValues = XLAllowedValues.List;
                typeColumnValidation.InCellDropdown = true;
                typeColumnValidation.List(hazardClassificationSheet.Range("A1", $"A{hazardClassificationSheet.Rows().Count() - 1}"));

                xlWorkbook.SaveAs(designatedMemoryStream);
                return designatedMemoryStream.ToArray();
            }
        }

        #endregion
    }
}