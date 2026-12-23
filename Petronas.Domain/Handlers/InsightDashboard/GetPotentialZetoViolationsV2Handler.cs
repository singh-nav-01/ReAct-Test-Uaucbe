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
    public class GetPotentialZetoViolationsV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialZetoViolationsCommand, PotentialZetoViolationsViewModel>
    {
        public GetPotentialZetoViolationsV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PotentialZetoViolationsViewModel> ExecuteAsync(GetPotentialZetoViolationsCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            // Optimize Zeto query: should get from Analytic table
            var query = unitOfWork.SummaryZetoRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    PotentialZetoId = d.ZetoId,
                    ZetoDescription = d.Zeto.ZetoDescription,
                    IsActiveMisc = d.Zeto.IsActiveMisc,

                    HasZetoImage = d.Zeto.Image != null,
                    HasMiscZetoImage = d.Zeto.MiscImage != null,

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
                    AiscObservationSource = null,
                });

            query = this.ApplyFilterV2(query, request);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);

            var result = new PotentialZetoViolationsViewModel()
            {
                Total = query.Any() ? query.Sum(d => d.ReportCount) : 0
            };

            // grouping
            var grpQuery = query.GroupBy(d => new { d.PotentialZetoId, d.ZetoDescription, d.HasZetoImage, d.HasMiscZetoImage })
               .Select(grp => new PotentialZetoViolationsModel()
               {
                   PotentialZetoId = grp.Key.PotentialZetoId,
                   HasImage = grp.Key.HasZetoImage,
                   IsMisc = request.IsMisc,
                   HasMiscZetoImage = grp.Key.HasMiscZetoImage,
                   Name = grp.Key.ZetoDescription,
                   Total = grp.Sum(d => d.ReportCount)
               });

            // Order of grouping
            grpQuery = grpQuery.OrderByDescending(d => d.Total).ThenBy(d => d.Name);

            if (request.Top != null) grpQuery = grpQuery.Take(request.Top.Value);

            result.Items = grpQuery.ToList();

            #region Fake Data
            //var result = new List<PotentialViewModel>()
            //{
            //    new PotentialViewModel() {ImgUrl= "/assets/images/dashboard/icons/Potential_01.png", Name= "Work with a valid work permit (PTW) required by the job", Total= 50},
            //    new PotentialViewModel() {ImgUrl= "/assets/images/dashboard/icons/Potential_02.png", Name= "Verify energy isolcation before work", Total= 35},
            //    new PotentialViewModel() {ImgUrl= "/assets/images/dashboard/icons/Potential_03.png", Name= "Obtain authorisation before overriding of disabling safty critical equipment", Total= 40},
            //}; 
            #endregion

            return result;
        }
    }
}