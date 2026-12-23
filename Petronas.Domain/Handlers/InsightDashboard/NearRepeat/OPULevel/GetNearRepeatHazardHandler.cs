using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetNearRepeatHazardHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatHazardCommand, NearRepeatHazardViewModel>
    {
        public GetNearRepeatHazardHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatHazardViewModel> ExecuteAsync(GetNearRepeatHazardCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklist.Name,
                    HazardClassification = d.ParentChecklist.Type,
                    Observation = d.UAUCReport.Observation,
                    Status = d.UAUCReport.Status,
                    ObservationDateTime = d.UAUCReport.ObservationDateTime,
                    Rid = d.UAUCReport.Analytic.Rid,
                    //Duplicate = d.UAUCReport.Analytic.Duplicate,
                    ReportId = d.UAUCReportId,

                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
                    IsWFH = d.UAUCReport.IsWFH,
                    IsStaff = d.UAUCReport.IsStaff,
                    LocationId = d.UAUCReport.LocationId,
                    OpuId = d.UAUCReport.MDEnterpriseId,
                    BuId = d.UAUCReport.BuId,
                    LocationPdtId = d.UAUCReport.LocationPdtId,
                    OpuPdtId = d.UAUCReport.MDEnterprisePdtId,
                    BuPdtId = d.UAUCReport.BuPdtId,
                    AiscObservationSource = d.UAUCReport.AiscObservationSource,

                    CompanyOid = d.UAUCReport.CompanyOid,
                    SponsoringDepartmentId = d.UAUCReport.SponsoringDepartmentId,
                    SubDepartmentId = d.UAUCReport.SubDepartmentId,
                });

            query = query.Where(d => d.Rid > 0);
            //query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
            query = this.ApplyFilter(query, request, false);
            if (!string.IsNullOrEmpty(request.Observation))
                query = query.Where(x => x.Observation == request.Observation);

            query = query.Where(d => d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
                || d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);

            var grpDataItems = query.GroupBy(d => new { d.ParentChecklistId, d.ParentChecklistName })
                .Select(grp => new NearRepeatHazardColumnChartForOpuModel()
                {
                    Id = grp.Key.ParentChecklistId,
                    Name = grp.Key.ParentChecklistName,
                    Value = grp.Select(d => d.ReportId).Distinct().Count()
                })
                .OrderByDescending(d => d.Value)
                .ToList();

            var result = new NearRepeatHazardViewModel()
            {
                Items = grpDataItems.SplitList(request.PageSize)
            };

            #region Fake Data

            //var result = new NearRepeatHazardColumnChartForOpuViewModel() {
            //    new List<NearRepeatHazardColumnChartForOpuViewModel>
            //    {
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Downstream", Total= 20},
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Upstream", Total= 18},
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Others", Total= 2},
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Gas & New Energy", Total= 6},
            //    },
            //    new List<NearRepeatHazardColumnChartForOpuViewModel>
            //    {
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Downstream 2", Total= 20},
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Upstream 2", Total= 18},
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Others 2", Total= 2},
            //        new NearRepeatHazardColumnChartForOpuViewModel { Name= "Gas & New Energy 2", Total= 6},
            //    }
            //};

            #endregion

            return result;
        }
    }
}
