using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Models.ImportTemplates;
using Petronas.Domain.ViewModel.ImportTemplates;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IImportTemplateService
    {
        #region Methods

        /// <summary>
        /// Download template file which is for importing user into system.
        /// </summary>
        /// <returns></returns>
        Task<DownloadImportTemplateResultViewModel> DownloadImportTemplateAsync(DownloadSampleImportTemplateCommand command);

        /// <summary>
        /// Download user import history report file which is for importing user into system.
        /// </summary>
        /// <returns></returns>
        Task<DownloadImportTemplateResultViewModel> DownloadUploadedImportTemplateAsync(DownloadUploadedImportTemplateCommand command);

        /// <summary>
        /// Upload template file which contains user data for importing to database.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        Task<UploadImportTemplateResult> UploadImportTemplateAsync(UploadImportTemplateCommand command);

        /// <summary>
        /// Search user import templates asynchronously.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        Task<PaginatedResult<ImportTemplateHistoryViewModel>> SearchImportTemplatesAsync(SearchImportTemplateUploadHistoriesCommand command);

        /// <summary>
        /// Whether template file is a valid user import file.
        /// </summary>
        /// <returns></returns>
        bool IsValidImportTemplateFile(byte[] content);

        Task<ExportUsersTempalteViewModel> ExportUsersByEnterprise(ExportListUserByEnterpriseCommand command);

        Task<ImportUsersToUpdateDepartmentViewModel> ImportUsersUpdateDepartment(ImportUsersUpdateDepartmentCommand command);

        #endregion
    }
}