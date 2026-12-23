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
    public class GetNearRepeatInReportedUAUCV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatInReportedUAUCCommand, NearRepeatInReportedUAUCViewModel>
    {
        public GetNearRepeatInReportedUAUCV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatInReportedUAUCViewModel> ExecuteAsync(GetNearRepeatInReportedUAUCCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryNearRepeatRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,
                    Duplicate = d.Duplicate,
                    IsStaff = d.IsStaff,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.OpuPdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request, false);
            query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat
                        || d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate); // remove request: NR tab is equal to both Duplicate = 1 and Duplicate = 0

            var groupDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct })
                .Select(grp => new
                {
                    IsUnsafeAct = grp.Key.IsUnsafeAct,
                    IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                    IsSafeAct = grp.Key.IsSafeAct,
                    Total = grp.Select(d => d.ReportCount).Sum()
                })
                .ToList();

            var result = new NearRepeatInReportedUAUCViewModel();
            result.Items = new List<NearRepeatInReportedUAUCModel>()
            {
                new NearRepeatInReportedUAUCModel()
                {
                    Name = Constant.UAUC.HazardClassification.UnsafeAct,
                    Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct,
                    Value = groupDataItems.Where(d => d.IsUnsafeAct).Sum(d => d.Total)
                },
                new NearRepeatInReportedUAUCModel()
                {
                    Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                    Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition,
                    Value = groupDataItems.Where(d => d.IsUnsafeCondition).Sum(d => d.Total)
                },
                new NearRepeatInReportedUAUCModel()
                {
                    Name = Constant.UAUC.HazardClassification.SafeAct,
                    Color = Constant.UAUCInsight.HazardClassificationColor.SafeAct,
                    Value = groupDataItems.Where(d => d.IsSafeAct).Sum(d => d.Total)
                },
            };
            result.Items = result.Items.Where(d => d.Value > 0).ToList();

            #region Fake Data
            //var result = new NearRepeatInReportedUAUCViewModel[]
            //    {
            //    new NearRepeatInReportedUAUCViewModel() { Name=  "Unsafe Act", Value = 68, Color= "#00a19c" } ,
            //    new NearRepeatInReportedUAUCViewModel() { Name=  "Unsafe Condition", Value = 42, Color= "#cfcade" } ,
            //    new NearRepeatInReportedUAUCViewModel() { Name=  "Safe Act", Value = 18, Color= "#57478d" } ,
            //    };
            #endregion

            return result;
        }
    }
}