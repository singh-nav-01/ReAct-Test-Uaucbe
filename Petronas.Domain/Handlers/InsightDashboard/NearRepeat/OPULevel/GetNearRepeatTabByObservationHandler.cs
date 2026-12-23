using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetNearRepeatTabByObservationHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatTabByObservationCommand, List<NearRepeatTabByObservationViewModel>>
    {
        public GetNearRepeatTabByObservationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<NearRepeatTabByObservationViewModel>> ExecuteAsync(GetNearRepeatTabByObservationCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    Rid = d.Analytic.Rid,
                    Observation = d.Observation,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.Rid > 0);
            //query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
            query = this.ApplyFilter(query, request, false);

            var result = query.GroupBy(d => d.Observation)
               .Select(grp => new NearRepeatTabByObservationViewModel
               {
                   Organization = grp.Key,
                   Count = grp.Count()
               })
               .OrderByDescending(d => d.Count)
               .Take(request.Limit)
               .ToList();

            result = result.Where(x => x.Count > 0).ToList();

            return result;
        }
    }
}
