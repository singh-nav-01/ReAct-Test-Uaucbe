using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Models.ImportTemplates;
using Petronas.Domain.ViewModel.ImportTemplates;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public class ImportTemplateService : BaseService, IImportTemplateService
    {
        #region Constructor

        public ImportTemplateService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public virtual Task<DownloadImportTemplateResultViewModel> DownloadImportTemplateAsync(
            DownloadSampleImportTemplateCommand command)
        {
            return commandProcessor.ProcessAsync<DownloadSampleImportTemplateCommand, DownloadImportTemplateResultViewModel>(command);
        }

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public virtual Task<DownloadImportTemplateResultViewModel> DownloadUploadedImportTemplateAsync(
            DownloadUploadedImportTemplateCommand command)
        {
            return commandProcessor
                .ProcessAsync<DownloadUploadedImportTemplateCommand, DownloadImportTemplateResultViewModel>(command);
        }

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public virtual Task<UploadImportTemplateResult> UploadImportTemplateAsync(UploadImportTemplateCommand command)
        {
            if (!IsValidImportTemplateFile(command.Attachment.Buffer))
                return Task.FromResult(new UploadImportTemplateResult(HttpStatusCode.Forbidden,
                    "invalid_template_format"));

            commandProcessor.ProcessAsync(command);

            return Task.FromResult(new UploadImportTemplateResult(HttpStatusCode.OK, null));
        }

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public virtual Task<PaginatedResult<ImportTemplateHistoryViewModel>> SearchImportTemplatesAsync(
            SearchImportTemplateUploadHistoriesCommand command)
        {
            return commandProcessor
                .ProcessAsync<SearchImportTemplateUploadHistoriesCommand,
                    PaginatedResult<ImportTemplateHistoryViewModel>>(command);
        }

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public virtual bool IsValidImportTemplateFile(byte[] content)
        {
            try
            {
                // Open to read work book.
                using (var uploadedExcelStream = new MemoryStream(content))
                using (var workbook = new XLWorkbook(uploadedExcelStream))
                {
                    return true;
                }
            }
            catch (Exception exception)
            {
                return false;
            }
        }

        public virtual Task<ExportUsersTempalteViewModel> ExportUsersByEnterprise(ExportListUserByEnterpriseCommand command)
        {
            return commandProcessor.ProcessAsync<ExportListUserByEnterpriseCommand, ExportUsersTempalteViewModel>(command);
        }

        public virtual Task<ImportUsersToUpdateDepartmentViewModel> ImportUsersUpdateDepartment(ImportUsersUpdateDepartmentCommand command)
        {
            return commandProcessor.ProcessAsync<ImportUsersUpdateDepartmentCommand, ImportUsersToUpdateDepartmentViewModel>(command);
        }

        #endregion
    }
}