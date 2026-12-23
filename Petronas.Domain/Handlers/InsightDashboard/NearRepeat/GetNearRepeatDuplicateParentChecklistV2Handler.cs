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
    public class GetNearRepeatDuplicateParentChecklistV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatDuplicateParentChecklistCommand, NearRepeatDuplicateParentCheclistViewModel>
    {
        public GetNearRepeatDuplicateParentChecklistV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatDuplicateParentCheclistViewModel> ExecuteAsync(GetNearRepeatDuplicateParentChecklistCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryNearRepeatParentChecklistDetailsRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    IllnessInjury = d.IllnessInjury,
                    FireExplosion = d.FireExplosion,
                    Lopc = d.Lopc,
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklist.Name,
                    Duplicate = d.Duplicate,
                    IsStaff = d.IsStaff,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request, false);
            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                default:
                    break;
            }

            if (request.ParentChecklistName != null)
                query = query.Where(d => d.ParentChecklistName == request.ParentChecklistName);

            query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate);

            var result = new NearRepeatDuplicateParentCheclistViewModel();
            var groupDataItems = query.GroupBy(d => new { d.ParentChecklistName })
                .Select(gr => new BaseChartViewModel()
                {
                    Name = gr.Key.ParentChecklistName,
                    Value = gr.Sum(d => d.ReportCount)
                })
                .OrderByDescending(d => d.Value)
                .ToList();

            result.Items = groupDataItems.SplitList(request.Top);

            #region Fake Data
            //var result = new NearRepeatDuplicateParentCheclistViewModel
            //{
            //    Items = new List<List<BaseChartViewModel>>
            //    {
            //        new List<BaseChartViewModel>()
            //        {
            //            new BaseChartViewModel { Name = "Leaked Equipment", Value = 25 },
            //            new BaseChartViewModel { Name = "Scattered/Left object", Value = 17 },
            //            new BaseChartViewModel { Name = "Leaked Plug", Value = 13 },
            //            new BaseChartViewModel { Name = "Hazard Housekeeping", Value = 10 },
            //            new BaseChartViewModel { Name = "Oil Leakage", Value = 8 }
            //        }
            //    }
            //};


            //if (request.BuId != null)
            //{
            //    result = new NearRepeatDuplicateParentCheclistViewModel()
            //    {
            //        Items = new List<List<BaseChartViewModel>>
            //        {
            //            new List<BaseChartViewModel>()
            //            {
            //                new BaseChartViewModel { Name = "Leaked Equipment", Value = 13 },
            //                new BaseChartViewModel { Name = "Scattered/Left object", Value = 5 },
            //                new BaseChartViewModel { Name = "Leaked Plug", Value = 3 },
            //                new BaseChartViewModel { Name = "Hazard Housekeeping", Value = 2 },
            //                new BaseChartViewModel { Name = "Oil Leakage", Value = 1 }
            //            }
            //        }
            //    };
            //}
            #endregion

            return result;
        }
    }
}
