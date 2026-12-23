using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetTopActivitiesHandler : BaseInsightDashboardHandler, ICommandHandler<GetTopActivitiesCommand, TopActivitiesViewModel>
    {
        public GetTopActivitiesHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<TopActivitiesViewModel> ExecuteAsync(GetTopActivitiesCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportActivityRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    ReportId = d.UAUCReportId,
                    Status = d.UAUCReport.Status,
                    ObservationDateTime = d.UAUCReport.ObservationDateTime,

                    ActivityName = d.Activity.Name,

                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
                    IsWFH = d.UAUCReport.IsWFH,
                    IsStaff = d.UAUCReport.IsStaff,
                    LocationId = d.UAUCReport.LocationId,
                    OpuId = d.UAUCReport.MDEnterpriseId,
                    BuId = d.UAUCReport.BuId,
                    LocationPdtId = d.UAUCReport.LocationPdtId,
                    OpuPdtId = d.UAUCReport.MDEnterprisePdtId,
                    BuPdtId = d.UAUCReport.BuPdtId,

                    CompanyOid = d.UAUCReport.CompanyOid,
                    SponsoringDepartmentId = d.UAUCReport.SponsoringDepartmentId,
                    SubDepartmentId = d.UAUCReport.SubDepartmentId,
                    AiscObservationSource = d.UAUCReport.AiscObservationSource,
                });

            query = query.Where(d => !string.IsNullOrEmpty(d.ActivityName));
            query = this.ApplyFilter(query, request);

            var result = new TopActivitiesViewModel();

            result.Items = query.GroupBy(d => d.ActivityName)
                .Select(grp => new TopActivitiesModel()
                {
                    Name = grp.Key,
                    Value = grp.Select(d => d.ReportId).Distinct().Count()
                })
                .OrderByDescending(d => d.Value)
                .Skip(0).Take(request.Top)
                .ToList();

            //#region Fake Data
            //var result = new TopActivitiesViewModel()
            //{
            //    Items = new List<TopActivitiesModel>
            //    {
            //        new TopActivitiesModel
            //        {
            //            Id = Guid.NewGuid(),
            //            Name = "Confined Space",
            //            Value = 120
            //        },
            //        new TopActivitiesModel
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Hot Work",
            //            Value= 100
            //        },
            //        new TopActivitiesModel
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Annual Handing",
            //            Value= 88
            //        },
            //        new TopActivitiesModel
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Activity 4",
            //            Value= 79
            //        },
            //        new TopActivitiesModel
            //        {
            //            Id = Guid.NewGuid(),
            //            Name= "Activity 5",
            //            Value= 39
            //        },
            //    }
            //};
            //#endregion

            return result;
        }
    }
}
