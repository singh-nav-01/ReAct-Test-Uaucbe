using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.ImportTemplates;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    public class SearchImportTemplateUploadHistoriesCommandHandler : ICommandHandler<SearchImportTemplateUploadHistoriesCommand, PaginatedResult<ImportTemplateHistoryViewModel>>
    {
        #region Properties

        private readonly IPetronasUnitOfWork _unitOfWork;
        private readonly IApplicationSignInManager _applicationSignInManager;
        #endregion

        #region Constructors

        public SearchImportTemplateUploadHistoriesCommandHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager applicationSignInManager)
        {
            _unitOfWork = unitOfWork;
            _applicationSignInManager = applicationSignInManager;
        }

        #endregion

        #region Methods

        public virtual async Task<PaginatedResult<ImportTemplateHistoryViewModel>> ExecuteAsync(SearchImportTemplateUploadHistoriesCommand request)
        {
            var opuIds = _applicationSignInManager.ListSelectedOpuIds;
            // Find template import histories.
            var importTemplateUploadHistories = _unitOfWork.ImportTemplateUploadHistoriesRepository
                .GetQuery(c => c.MDEnterpriseId.HasValue && opuIds.Contains(c.MDEnterpriseId.Value));

            // Time when attachment is imported.
            var importedFrom = request.ImportedFrom;
            var importedTo = request.ImportedTo;

            if (importedFrom != null)
            {
                importedFrom = new DateTime(importedFrom.Value.Year, importedFrom.Value.Month, importedFrom.Value.Day, 0, 0, 0);
                importTemplateUploadHistories = importTemplateUploadHistories
                    .Where(x => x.InsertedAt >= importedFrom.Value);
            }

            if (importedTo != null)
            {
                importedTo = new DateTime(importedTo.Value.Year, importedTo.Value.Month, importedTo.Value.Day, 23, 59, 59);
                importTemplateUploadHistories = importTemplateUploadHistories
                    .Where(x => x.InsertedAt <= importedTo.Value);
            }

            if (request.Categories != null && request.Categories.Count > 0)
            {
                importTemplateUploadHistories = importTemplateUploadHistories
                    .Where(x => request.Categories.Contains(x.Category));
            }

            // Count total records match to the condition.
            var totalCount = await importTemplateUploadHistories.CountAsync();

            // Get the conditions satisfied records to memory.
            var loadImportedTemplateUploadHistoriesResult = await importTemplateUploadHistories
                .Select(x => new
                {
                    x.Id,
                    x.FileName,
                    x.Error,
                    x.Category,
                    x.InsertedAt,
                    TotalInsertedRecords = x.TotalRecords,
                    x.InsertedById,
                    x.Progress
                })
                .ToListAsync();

            // Enlist user ids that need to be found.
            // Use api processing instead of joining table to prevent database overloaded.
            // List of user ids will be the combination of insertedById and updatedById.

            var userIds = loadImportedTemplateUploadHistoriesResult.Select(x => x.InsertedById);
            userIds = userIds.Distinct();

            // Find users using ids.
            var applicationUsers = _unitOfWork.UserRepository.GetQuery();
            applicationUsers = applicationUsers.Where(x => userIds.Contains(x.Id));

            // Take every user that satisfies the search condition.
            var loadedApplicationUsers = await applicationUsers.ToListAsync();

            // Initialize load result.
            var loadUserImportTemplateHistories = (from loadedImportTemplateHistory in loadImportedTemplateUploadHistoriesResult
                                                   join loadedApplicationUser in loadedApplicationUsers on loadedImportTemplateHistory.InsertedById equals
                                                       loadedApplicationUser.Id
                                                   select new ImportTemplateHistoryViewModel
                                                   {
                                                       Id = loadedImportTemplateHistory.Id,
                                                       Error = loadedImportTemplateHistory.Error,
                                                       FileName = loadedImportTemplateHistory.FileName,
                                                       InsertedAt = loadedImportTemplateHistory.InsertedAt,
                                                       TotalInsertedRecords = loadedImportTemplateHistory.TotalInsertedRecords,
                                                       InsertedBy = loadedApplicationUser.UserName,
                                                       Category = loadedImportTemplateHistory.Category,
                                                       Progress = loadedImportTemplateHistory.Progress
                                                   });


            if (!string.IsNullOrEmpty(request.OrderBy))
                loadUserImportTemplateHistories = loadUserImportTemplateHistories.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                loadUserImportTemplateHistories = loadUserImportTemplateHistories.OrderBy(o => o.InsertedAt);

            // Cast enumerable to list.
            var importTemplateHistoryViewModels = loadUserImportTemplateHistories.ToList();

            var results = importTemplateHistoryViewModels
                .Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToList();


            return new PaginatedResult<ImportTemplateHistoryViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                results);
        }

        #endregion
    }
}