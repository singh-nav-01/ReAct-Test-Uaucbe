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
    public class HazardSubCategoryByTypeV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardSubCategoryByTypeCommand, HazardSubCategoryByTypeViewModel>
    {
        public HazardSubCategoryByTypeV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<HazardSubCategoryByTypeViewModel> ExecuteAsync(GetHazardSubCategoryByTypeCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardExtensionRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklistName,
                    ChecklistName = d.ChecklistName,

                    HazardClassification = d.HazardClassification,
                    ReportCount = d.ReportCount,

                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,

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

            query = this.ApplyFilterV2(query, request);

            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                query = query.Where(x => x.ParentChecklistName.Equals(request.ParentChecklistName));

            query = query.Where(d => d.HazardClassification == request.HazardClassification);

            var groupQueryDataItems = query.GroupBy(d => new { d.ChecklistName })
                .Select(gr => new HazardSubCategoryByTypeModel()
                {
                    //ParentChecklistId = gr.Key.ParentChecklistId,
                    Name = gr.Key.ChecklistName,
                    Value = gr.Sum(d => d.ReportCount)
                });

            var result = new HazardSubCategoryByTypeViewModel()
            {
                TotalCount = groupQueryDataItems.Count()
            };

            groupQueryDataItems = groupQueryDataItems.OrderByDescending(d => d.Value);

            if (request.Top != null)
                groupQueryDataItems = groupQueryDataItems.Take(request.Top.Value);

            result.Items = groupQueryDataItems.ToList();

            #region Fake data
            //var result = new HazardSubCategoryByTypeViewModel()
            //{
            //    Items = new List<HazardSubCategoryByTypeModel>()
            //    {
            //        new HazardByTypeModel() { Name = "Leaked Equiment", Value = 25 },
            //        new HazardByTypeModel() { Name = "Scattered/Left object", Value = 17 },
            //        new HazardByTypeModel() { Name = "Leaked Plug", Value = 13 },
            //        new HazardByTypeModel() { Name = "Hazard Housekeeping", Value = 10 },
            //        new HazardByTypeModel() { Name = "Oil Leakage", Value = 8 },
            //    }
            //}; 
            #endregion

            return result;
        }
    }
}

