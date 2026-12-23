using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.UAUC
{
    public class SearchReportByObserverNameHandler : BaseHandler, ICommandHandler<UAUCReportViewCommand, PaginatedResult<ReportingByObserverNameViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;

        public SearchReportByObserverNameHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public PaginatedResult<ReportingByObserverNameViewModel> Execute(UAUCReportViewCommand request)
        {
            throw new NotImplementedException();
        }
        public async Task<PaginatedResult<ReportingByObserverNameViewModel>> ExecuteAsync(UAUCReportViewCommand request)
        {
            var opuIds = _signInManager.ListSelectedOpuIds;
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var pageIndex = request.PageNumber;

            var query = unitOfWork.UAUCReportRepository
                .GetQuery()
                .Where(c => !string.IsNullOrEmpty(c.Reporter) && opuIds.Contains(c.MDEnterpriseId)
                            && c.LocationId.HasValue
                            && (c.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.Endorsed)
                                || c.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.Approved)
                                || c.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.Closed)));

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

            // Reporter
            if (!string.IsNullOrEmpty(request.Reporter))
            {

                query = query.Where(x => x.Reporter.Equals(request.Reporter));
            }

            if (request.LocationIds.Any())
            {

                query = query.Where(r => request.LocationIds.Contains(r.LocationId.Value));
            }
            // Selected Locations

            var reportItems = from q in query
                              select new
                              {
                                  Reporter = q.Reporter,
                                  ObserverCategory =
                                  q.ReporterId.HasValue ?
                                    referenceUsers.Where(c => c.Id == q.ReporterId).Select(c => c.CredentialSource).FirstOrDefault() != null ?
                                    referenceUsers.Where(c => c.Id == q.ReporterId).Select(c => c.CredentialSource.DomainName).FirstOrDefault()
                                    : EnumerationItemName.ObserverCategory.Contractor
                                  : EnumerationItemName.ObserverCategory.Contractor,
                                  IsUa = q.IsUnsafeAct,
                                  IsUc = q.IsUnsafeCondition,
                                  IsSafeAct = q.IsSafeAct,
                                  LocationName = q.Location != null ? q.Location.Name : string.Empty
                              };

            if (request.ObserverCategoryId.HasValue)
            {
                if (request.ObserverCategoryId.Value == Guid.Empty)
                {
                    reportItems = reportItems.Where(x => x.ObserverCategory == EnumerationItemName.ObserverCategory.Contractor);

                }
                else
                {
                    var observerCategoryName = unitOfWork.CredentialSourceRepository.GetQuery().Where(x => x.Id == request.ObserverCategoryId).Select(x => x.DomainName).FirstOrDefault();
                    reportItems = reportItems.Where(x => x.ObserverCategory == observerCategoryName);
                }
            }

            var joinedQuery = reportItems.GroupBy(r => new
            {
                r.LocationName,
                r.Reporter,
                r.ObserverCategory,
            }).ToList()
            .Select(x => new ReportingByObserverNameViewModel()
            {
                Reporter = x.Key.Reporter,
                ObserverCategory = x.Key.ObserverCategory,
                LocationName = x.Key.LocationName,
                Ua = x.Count(y => y.IsUa),
                Uc = x.Count(y => y.IsUc),
                SafeAct = x.Count(y => y.IsSafeAct),
                Total = x.Count(y => y.IsUa) + x.Count(y => y.IsUc) + x.Count(y => y.IsSafeAct),
            });

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(o => o.Reporter);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }


            var result = new List<ReportingByObserverNameViewModel>();
            if (!request.IsExport)
            {
                result = joinedQuery
                  .Skip(pageIndex * request.PageSize)
                  .Take(request.PageSize).ToList();
            }
            else
            {
                result = joinedQuery.ToList();
            }

            var totalCount = joinedQuery.Count();
            return new PaginatedResult<ReportingByObserverNameViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
