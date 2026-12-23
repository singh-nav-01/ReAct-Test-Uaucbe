using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPotentialIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentCommand, List<PotentialIncidentViewModel>>
    {
        public GetPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<PotentialIncidentViewModel>> ExecuteAsync(GetPotentialIncidentCommand request)
        {
            request.ShowFirstDayOfMonth = true;
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);
            query = this.ApplyFilter(query, request);

            var result = new List<PotentialIncidentViewModel>();

            var grpDateItems = query.GroupBy(d => new { d.ObservationDateTime, d.IllnessInjury, d.FireExplosion, d.Lopc })
                .Select(grp => new UAUCInsightIncidentDateGroupDto()
                {
                    IllnessInjury = grp.Key.IllnessInjury,
                    FireExplosion = grp.Key.FireExplosion,
                    Lopc = grp.Key.Lopc,
                    Date = grp.Key.ObservationDateTime,
                    Count = grp.Count()
                })
                .ToList();

            // Only show 7 nodes - 7 days with endDate filter
            var fromDate = request.StartDate.Value;
            if (request.EndDate != null && request.StartDate != null
                && (request.EndDate - request.StartDate).Value.Days > 6)
            {
                fromDate = request.EndDate.Value.Date.AddDays(-6);
            }

            var totalSpanDays = (request.EndDate - request.StartDate).Value.TotalDays;

            // InjuryIllness
            var injuryIllnessModel = new PotentialIncidentViewModel()
            {
                Category = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                Total = grpDateItems.Where(d => d.IllnessInjury == true).Sum(d => d.Count),
                AverageValue = Math.Round(grpDateItems.Where(d => d.IllnessInjury == true).Sum(d => d.Count) / totalSpanDays, 0),
            };
            foreach (var dt in DateTimeHelper.EachDay(fromDate, request.EndDate.Value))
            {
                var item = new PotentialIncidentModel()
                {
                    Date = dt,
                    IsShow = true,
                    Value = grpDateItems.Where(d => d.IllnessInjury == true && d.Date.Value.Date == dt).Sum(d => d.Count)
                };
                injuryIllnessModel.Items.Add(item);
            }
            #region Old Code - Show total on date range filter
            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //{
            //    var item = new PotentialIncidentModel()
            //    {
            //        Date = date,
            //        IsShow = isShow,
            //        Value = countItems
            //    };
            //    injuryIllnessModel.Items.Add(item);
            //    return "";
            //}, (d => d.IllnessInjury == true));
            #endregion
            result.Add(injuryIllnessModel);

            // FireExplosion
            var fireExplosionModel = new PotentialIncidentViewModel()
            {
                Category = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                Total = grpDateItems.Where(d => d.FireExplosion == true).Sum(d => d.Count),
                AverageValue = Math.Round(grpDateItems.Where(d => d.FireExplosion == true).Sum(d => d.Count) / totalSpanDays, 0),
            };
            foreach (var dt in DateTimeHelper.EachDay(fromDate, request.EndDate.Value))
            {
                var item = new PotentialIncidentModel()
                {
                    Date = dt,
                    IsShow = true,
                    Value = grpDateItems.Where(d => d.FireExplosion == true && d.Date.Value.Date == dt).Sum(d => d.Count)
                };
                fireExplosionModel.Items.Add(item);
            }
            #region Old Code - Show total on date range filter
            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //{
            //    var item = new PotentialIncidentModel()
            //    {
            //        Date = date,
            //        IsShow = isShow,
            //        Value = countItems
            //    };
            //    fireExplosionModel.Items.Add(item);
            //    return "";
            //}, (d => d.FireExplosion == true)); 
            #endregion
            result.Add(fireExplosionModel);

            // lopc
            var lopcModel = new PotentialIncidentViewModel()
            {
                Category = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                Total = grpDateItems.Where(d => d.Lopc == true).Sum(d => d.Count),
                AverageValue = Math.Round(grpDateItems.Where(d => d.Lopc == true).Sum(d => d.Count) / totalSpanDays, 0),
            };
            foreach (var dt in DateTimeHelper.EachDay(fromDate, request.EndDate.Value))
            {
                var item = new PotentialIncidentModel()
                {
                    Date = dt,
                    IsShow = true,
                    Value = grpDateItems.Where(d => d.Lopc == true && d.Date.Value.Date == dt).Sum(d => d.Count)
                };
                lopcModel.Items.Add(item);
            }
            #region Old Code - Show total on date range filter
            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //{
            //    var item = new PotentialIncidentModel()
            //    {
            //        Date = date,
            //        IsShow = isShow,
            //        Value = countItems
            //    };
            //    lopcModel.Items.Add(item);
            //    return "";
            //}, (d => d.Lopc == true)); 
            #endregion
            result.Add(lopcModel);

            //#region Fake data
            //var time = DateTime.Today;
            //var result = new List<PotentialIncidentViewModel>();

            //// InjuryIllness
            //var InjuryIllnessModel = new PotentialIncidentViewModel()
            //{
            //    Category = Constant.UAUCInsight.PotentialIncidentCategory.InjuryIllness,
            //    Total = 200,
            //    Labels = new string[] {
            //        time.AddDays(-3).ToString("dd"),
            //        time.AddDays(-2).ToString("dd"),
            //        time.AddDays(-1).ToString("dd"),
            //        time.ToString("dd"),
            //        time.AddDays(1).ToString("dd"),
            //        time.AddDays(2).ToString("dd"),
            //        time.AddDays(3).ToString("dd"),
            //    },
            //    Datasets = new int[]
            //    {
            //            45, 35, 78, 45, 56, 78, 89
            //    }
            //};
            //result.Add(InjuryIllnessModel);

            //// FireExplosion
            //var FireExplosionModel = new PotentialIncidentViewModel()
            //{
            //    Category = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
            //    Total = 200,
            //    Labels = new string[] {
            //        time.AddDays(-3).ToString("dd"),
            //        time.AddDays(-2).ToString("dd"),
            //        time.AddDays(-1).ToString("dd"),
            //        time.ToString("dd"),
            //        time.AddDays(1).ToString("dd"),
            //        time.AddDays(2).ToString("dd"),
            //        time.AddDays(3).ToString("dd"),
            //    },
            //    Datasets = new int[]
            //    {
            //            45, 35, 78, 45, 56, 78, 89
            //    }
            //};
            //result.Add(FireExplosionModel);

            //// lopcModel
            //var lopcModel = new PotentialIncidentViewModel()
            //{
            //    Category = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainment,
            //    Total = 93,
            //    Labels = new string[] {
            //        time.AddDays(-3).ToString("dd"),
            //        time.AddDays(-2).ToString("dd"),
            //        time.AddDays(-1).ToString("dd"),
            //        time.ToString("dd"),
            //        time.AddDays(1).ToString("dd"),
            //        time.AddDays(2).ToString("dd"),
            //        time.AddDays(3).ToString("dd"),
            //    },
            //    Datasets = new int[]
            //    {
            //            45, 35, 78, 45, 56, 78, 89
            //    }
            //};
            //result.Add(lopcModel);
            //#endregion

            return result;
        }
    }
}