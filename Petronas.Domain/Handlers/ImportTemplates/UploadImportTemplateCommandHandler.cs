using Hangfire;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Jobs;
using Petronas.Model.Entities;
using Petronas.Model.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    public class UploadImportTemplateCommandHandler : ICommandHandler<UploadImportTemplateCommand>
    {
        #region Properties

        private readonly IPetronasUnitOfWork _unitOfWork;

        private readonly IBackgroundJobClient _backgroundJobClient;

        private readonly IApplicationSignInManager _applicationSignInManager;

        #endregion

        #region Constructor

        public UploadImportTemplateCommandHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager applicationSignInManager,
            IBackgroundJobClient backgroundJobClient)
        {
            _unitOfWork = unitOfWork;
            _applicationSignInManager = applicationSignInManager;
            _backgroundJobClient = backgroundJobClient;
        }

        public Task ExecuteAsync(UploadImportTemplateCommand request)
        {
            // Get attachment.
            var attachment = request.Attachment;

            var opuIds = _applicationSignInManager.ListSelectedOpuIds;
            if (opuIds.Count != 1)
                throw new Exception("Cannot update to node that isn't an OPU");

            // Get current selected opu.
            var opuId = opuIds.FirstOrDefault();

            // Get template category
            if (!Enum.TryParse<ImportTemplateCategories>(request.Category, true, out var templateCategory))
                throw new Exception("Invalid template category");

            // Initialize user template upload history.
            var importTemplateUploadHistory = new ImportTemplateUploadHistory();
            importTemplateUploadHistory.FileName = attachment.Name;
            importTemplateUploadHistory.Content = attachment.Buffer;
            importTemplateUploadHistory.MimeType = attachment.MediaType;
            importTemplateUploadHistory.Description = request.Description;
            importTemplateUploadHistory.Category = templateCategory;
            importTemplateUploadHistory.Progress = TemplateProgresses.Pending;
            importTemplateUploadHistory.MDEnterpriseId = opuId;

            // Update user template upload history.
            _unitOfWork.ImportTemplateUploadHistoriesRepository.Add(importTemplateUploadHistory);
            _unitOfWork.SaveChanges();

            // Base on the category, related background job will be called.
            switch (templateCategory)
            {
                case ImportTemplateCategories.User:
                    _backgroundJobClient.Enqueue((IImportUserTemplateJob importUserTemplateJob) =>
                        importUserTemplateJob.ImportUserAsync(importTemplateUploadHistory.Id, opuId));
                    break;

                case ImportTemplateCategories.Checklist:
                    _backgroundJobClient.Enqueue((IImportChecklistTemplateJob importChecklistTemplateJob) =>
                        importChecklistTemplateJob.ImportChecklistAsync(importTemplateUploadHistory.Id, opuId));
                    break;

                case ImportTemplateCategories.LocationStructure:
                    _backgroundJobClient.Enqueue((IImportLocationStructureJob importLocationStructureJob) =>
                        importLocationStructureJob.ImportLocationStructureAsync(importTemplateUploadHistory.Id, opuId));
                    break;
            }

            return Task.FromResult(0);
        }

        #endregion

        #region Methods

        #endregion

    }
}