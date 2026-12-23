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
    public class GetUAUCByLevelDonutChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetUAUCByLevelDonutChartCommand, UAUCByLevelDonutChartViewModel>
    {
        public GetUAUCByLevelDonutChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCByLevelDonutChartViewModel> ExecuteAsync(GetUAUCByLevelDonutChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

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

            query = this.ApplyFilter(query, request);

            var groupDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct })
                .Select(grp => new
                {
                    IsUnsafeAct = grp.Key.IsUnsafeAct,
                    IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                    IsSafeAct = grp.Key.IsSafeAct,
                    Total = grp.Count()
                })
                .ToList();

            var result = new UAUCByLevelDonutChartViewModel()
            {
                Total = groupDataItems.Sum(d => d.Total)
            };

            result.Items = new List<UAUCByLevelDonutChartModel>()
            {
                new UAUCByLevelDonutChartModel()
                {
                    Name = Constant.UAUC.HazardClassification.UnsafeAct,
                    Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct,
                    Value = groupDataItems.Where(d => d.IsUnsafeAct).Sum(d => d.Total)
                },
                new UAUCByLevelDonutChartModel()
                {
                    Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                    Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition,
                    Value = groupDataItems.Where(d => d.IsUnsafeCondition).Sum(d => d.Total)
                },
                new UAUCByLevelDonutChartModel()
                {
                    Name = Constant.UAUC.HazardClassification.SafeAct,
                    Color = Constant.UAUCInsight.HazardClassificationColor.SafeAct,
                    Value = groupDataItems.Where(d => d.IsSafeAct).Sum(d => d.Total)
                },
            };
            result.Items = result.Items.Where(d => d.Value > 0).ToList();

            #region Fake Data
            //var result = new UAUCByLevelDonutChartViewModel()
            //{
            //    Total = 45,
            //    Items = new List<UAUCByLevelDonutChartModel>()
            //    {
            //        new UAUCByLevelDonutChartModel() { Name = "Unsafe Act", Value = 68, Color = "#58478d" },
            //        new UAUCByLevelDonutChartModel() { Name = "Unsafe Condition", Value = 42, Color = "#ffbe4f" },
            //        new UAUCByLevelDonutChartModel() { Name = "Safe Act", Value = 18, Color = "#9ad8d2" },
            //    }
            //}; 
            #endregion

            return result;
        }
    }
}
