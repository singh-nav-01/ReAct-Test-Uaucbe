using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.ViewModel.ImportTemplates;
using System.Data.Entity;
using System.IO;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    public class DownloadTemplateImportHistoryCommandHandler : ICommandHandler<DownloadUploadedImportTemplateCommand, DownloadImportTemplateResultViewModel>
    {
        #region Properties

        private readonly IPetronasUnitOfWork _unitOfWork;

        #endregion

        #region Constructor

        public DownloadTemplateImportHistoryCommandHandler(IPetronasUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #endregion

        #region Methods

        public virtual async Task<DownloadImportTemplateResultViewModel> ExecuteAsync(DownloadUploadedImportTemplateCommand request)
        {
            // Get template file location.
            var uploadedImportTemplateHistories =
                _unitOfWork.ImportTemplateUploadHistoriesRepository.GetQuery(x => x.Id == request.ImportTemplateHistoryId);

            var uploadedImportTemplateHistory = await uploadedImportTemplateHistories.FirstOrDefaultAsync();
            if (uploadedImportTemplateHistory == null)
                throw new FileNotFoundException();

            var bytes = uploadedImportTemplateHistory.Content;
            var downloadUserImportTemplateResult = new DownloadImportTemplateResultViewModel();
            downloadUserImportTemplateResult.Content = bytes;
            downloadUserImportTemplateResult.FileName = Path.GetFileName(uploadedImportTemplateHistory.FileName);

            return downloadUserImportTemplateResult;
        }

        #endregion
    }
}