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
    public class SearchReportByLocationHandler : BaseHandler, ICommandHandler<UAUCReportViewCommand, PaginatedResult<ReportingByLocationViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;

        public SearchReportByLocationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public PaginatedResult<ReportingByLocationViewModel> Execute(UAUCReportViewCommand request)
        {
            throw new NotImplementedException();
        }
        public async Task<PaginatedResult<ReportingByLocationViewModel>> ExecuteAsync(UAUCReportViewCommand request)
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

            var lstReportIds = query.Select(r => r.Id);
            var listLocations = query.Select(r => r.LocationId);
            var locationDictionary = unitOfWork.MDLocationRepository.GetQuery()
                                        .Where(x => listLocations.Contains(x.Id))
                                        .Select(location => new { Id = location.Id, Name = location.Name });

            var lstActionItems = unitOfWork.ActionItemRepository.GetQuery()
                                    .Where(a => lstReportIds.Contains(a.UAUCReportId)).Select(x => x.UAUCReportId);

            var joinedQuery = query.GroupBy(r => r.LocationId.Value)
                                .Select(x => new ReportingByLocationViewModel()
                                {
                                    LocationName = locationDictionary.Where(l => l.Id == x.Key).Select(l => l.Name).FirstOrDefault(),
                                    Ua = x.Count(y => y.IsUnsafeAct),
                                    Uc = x.Count(y => y.IsUnsafeCondition),
                                    SafeAct = x.Count(y => y.IsSafeAct),
                                    Total = x.Count(y => y.IsUnsafeAct) + x.Count(y => y.IsUnsafeCondition) + x.Count(y => y.IsSafeAct),
                                    TotalActionitem = lstActionItems.Count(i => x.Select(n => n.Id).Contains(i)),
                                });


            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(o => o.Total);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = new List<ReportingByLocationViewModel>();
            if (!request.IsExport)
            {
                result = await joinedQuery.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();
            }
            else
            {
                result = await joinedQuery.ToListAsync();
            }
            var totalCount = joinedQuery.Count();
            return new PaginatedResult<ReportingByLocationViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
