using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SearchActionItemByReportHandler : BaseInsightDashboardHandler, ICommandHandler<SearchActionItemByReportCommand, PaginatedResult<ActionItemByReportViewModel>>
    {
        public SearchActionItemByReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<ActionItemByReportViewModel>> ExecuteAsync(SearchActionItemByReportCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            var query = unitOfWork.ActionItemRepository.GetQuery()
                .Select(d => new
                {
                    Id = d.Id,
                    ReportId = d.UAUCReportId,
                    ReportRefNo = d.UAUCReport.ReportNo,
                    RunningNumber = d.RunningNumber,

                    Description = d.ActionDescription,
                    Status = d.Status,
                    DueDate = d.DueDate,
                    ActionParty = d.ActionPartyId != null ?
                         new ObserverViewModel()
                         {
                             UserId = d.ActionPartyId.Value,
                             Name = d.ActionPartyUser.DisplayName,
                             HasImage = d.ActionPartyUser.ThumbnailPhoto != null,
                         } : null,
                    ActionVerifier = d.ActionVerifierId != null ?
                        new ObserverViewModel()
                        {
                            UserId = d.ActionVerifierUser.Id,
                            Name = d.ActionVerifierUser.DisplayName,
                            HasImage = d.ActionVerifierUser.ThumbnailPhoto != null,
                        } : null,
                });

            query = query.Where(d => d.ReportId == request.ReportId);

            // Select
            var q = query.Select(d => new ActionItemByReportViewModel()
            {
                ReportRefNo = d.ReportRefNo,
                RunningNumber = d.RunningNumber,

                Description = d.Description,
                Status = d.Status,
                DueDate = d.DueDate,
                ActionParty = d.ActionParty,
                ActionVerifier = d.ActionVerifier,
            });

            #region Order

            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                q = q.OrderBy(o => o.ReportRefNo).ThenBy(o => o.RunningNumber);
            }

            #endregion

            var totalCount = q.Count();
            var listItems = q.Skip(pageIndex * pageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<ActionItemByReportViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
