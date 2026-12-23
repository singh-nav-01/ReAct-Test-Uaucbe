using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.RegulatoryNonCompliance;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.RegulatoryNonCompliance;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.RegulatoryNonCompliance
{
    public class RegulatoryNonComplianceListingHandler : BaseHandler, ICommandHandler<RegulatoryNonComplianceListingCommand, PaginatedResult<RegulatoryNonComplianceViewModel>>
    {
        public RegulatoryNonComplianceListingHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public PaginatedResult<RegulatoryNonComplianceViewModel> Execute(RegulatoryNonComplianceListingCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<RegulatoryNonComplianceViewModel>> ExecuteAsync(RegulatoryNonComplianceListingCommand request)
        {
            var query = unitOfWork.RegulatoryNonComplianceRepository.GetQuery()
                .Where(t => t.FacilityMonthlyReportId == request.FacilityMonthlyReportId)
                .Select(t => new RegulatoryNonComplianceViewModel
                {
                    Id = t.Id,
                    FacilityMonthlyReportId = t.FacilityMonthlyReportId,
                    IsFineorCompound = t.IsFineorCompound,
                    TypeofNonCompliance = t.TypeofNonCompliance,
                    TypeofNonComplianceOtherSpecify = t.TypeofNonComplianceOtherSpecify,
                    Description = t.Description,
                    Authority = t.Authority,
                    AuthorityOtherSpecify = t.AuthorityOtherSpecify,
                    InsertedAt = t.InsertedAt
                });

            var totalCount = query.Count();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderByDescending(o => o.Description);

            var result = await query.Skip(request.PageNumber * request.PageSize).Take(request.PageSize).ToListAsync();

            return new PaginatedResult<RegulatoryNonComplianceViewModel>(
              request.PageNumber,
              request.PageSize,
              totalCount,
              result);
        }
    }
}
