using Petronas.Core.Command;
using Petronas.Core.Common;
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
    public class GetQualityCheckingHandler : BaseInsightDashboardHandler, ICommandHandler<GetQualityCheckingCommand, List<QualityCheckingViewModel>>
    {
        public GetQualityCheckingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<QualityCheckingViewModel>> ExecuteAsync(GetQualityCheckingCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    PoorQuality = d.Analytic.PoorQuality,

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

            query = query.Where(x => x.IsNearMiss == false);

            query = query.Where(d => d.PoorQuality != null);
            query = this.ApplyFilter(query, request);

            var result = query.GroupBy(d => d.PoorQuality)
                .Select(grp => new QualityCheckingViewModel()
                {
                    Name = grp.Key == true ? Constant.UAUCInsight.QualityCheckingType.Poor : Constant.UAUCInsight.QualityCheckingType.Good,
                    Value = grp.Count()
                })
                .OrderBy(d => d.Name)
                .ToList();

            return result;
        }
    }
}