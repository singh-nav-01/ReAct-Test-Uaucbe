using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.UAUC
{
    public class SearchReportByHazardClassificationHandler : BaseHandler, ICommandHandler<UAUCReportViewCommand, PaginatedResult<ReportingByHazardClassificationViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchReportByHazardClassificationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<ReportingByHazardClassificationViewModel> Execute(UAUCReportViewCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<ReportingByHazardClassificationViewModel>> ExecuteAsync(UAUCReportViewCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds;
            var pageIndex = request.PageNumber;

            var query = unitOfWork.UAUCReportRepository
                .GetQuery()
                .Where(c => opuId.Contains(c.MDEnterpriseId)
                            && c.LocationId.HasValue
                            && (c.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                || c.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                || c.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed));

            // Filter
            // From Month
            if (request.FromMonth != 0)
            {
                query = query.Where(r => r.ObservationDateTime.Value.Month >= request.FromMonth);
            }

            // To Month
            if (request.ToMonth != 0)
            {
                query = query.Where(r => r.ObservationDateTime.Value.Month <= request.ToMonth);
            }

            // Year
            if (request.InYear != 0)
            {
                query = query.Where(r => r.ObservationDateTime.Value.Year == request.InYear);
            }

            // Get Reference Users
            var referenceUsers = unitOfWork.UserRepository.GetQuery();

            // Observer Category
            if (request.ObserverCategoryId.HasValue)
            {
                var listIds = referenceUsers.Where(x => x.CredentialSourceId == request.ObserverCategoryId).Select(x => x.Id);
                if (request.ObserverCategoryId.Value == Guid.Empty)
                {
                    query = query.Where(x => (x.ReporterId.HasValue && referenceUsers.Where(c => c.Id == x.ReporterId).Select(c => c.CredentialSource).FirstOrDefault() == null)
                                            || (x.ReporterId == null)
                    );
                }
                else
                {
                    query = query.Where(x => x.ReporterId.HasValue && listIds.Contains(x.ReporterId.Value));
                }
            }

            // Reporter
            if (!string.IsNullOrEmpty(request.Reporter))
            {
                var reporterIds = referenceUsers
                    .Where(x => x.DisplayName.ToLower().Equals(request.Reporter.ToLower()))
                    .Select(x => x.Id).ToList();
                query = query.Where(x => (x.ReporterId.HasValue && reporterIds.Contains(x.ReporterId.Value))
                                         || (x.Reporter.Contains(request.Reporter)));
            }

            // Selected Locations
            if (request.LocationIds.Any())
            {
                query = query.Where(r => request.LocationIds.Contains(r.LocationId.Value));
            }

            var lstIdReport = query.Select(x => x.Id);
            var reportChecklist = unitOfWork.UAUCReportChecklistRepository.GetQuery()
                .Where(x => lstIdReport.Contains(x.UAUCReportId) && !x.UAUCReport.IsDeleted)
                .Select(x => new
                {
                    ReportId = x.UAUCReportId,
                    ChecklistName = x.Checklist.Name,
                });

            var joinedQuery = from q in query
                              join rc in reportChecklist on q.Id equals rc.ReportId into temp
                              from rc in temp.DefaultIfEmpty()
                              select new ReportingByHazardClassificationViewModel()
                              {
                                  Observation = q.Observation,
                                  Classification = q.HazardClassification,
                                  Reporter = q.Reporter,
                                  Status = q.Status,
                                  ObservationDate = q.ObservationDateTime.Value,
                                  ChecklistName = rc.ChecklistName,
                              };

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(o => o.ObservationDate);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }


            var result = new List<ReportingByHazardClassificationViewModel>();
            if (!request.IsExport)
            {
                result = await joinedQuery.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();
            }
            else
            {
                result = await joinedQuery.ToListAsync();
            }

            var totalCount = await joinedQuery.CountAsync();
            return new PaginatedResult<ReportingByHazardClassificationViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
