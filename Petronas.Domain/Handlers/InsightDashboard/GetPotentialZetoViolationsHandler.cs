//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetPotentialZetoViolationsHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialZetoViolationsCommand, PotentialZetoViolationsViewModel>
//    {
//        public GetPotentialZetoViolationsHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<PotentialZetoViolationsViewModel> ExecuteAsync(GetPotentialZetoViolationsCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            // Optimize Zeto query: should get from Analytic table
//            var query = unitOfWork.UAUCAnalyticRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    Status = d.Report.Status,
//                    ObservationDateTime = d.Report.ObservationDateTime,
//                    PotentialZetoId = d.PotentialZetoId,
//                    ZetoDescription = d.PotentialZeto.ZetoDescription,
//                    HasZetoImage = d.PotentialZeto.Image != null,
//                    HasMiscZetoImage = d.PotentialZeto.MiscImage != null,
//                    IsActiveMisc = d.PotentialZeto.IsActiveMisc,

//                    IsHideForUAUC = d.Report.Location.IsHideForUAUC,
//                    LocationId = d.Report.LocationId,
//                    OpuId = d.Report.MDEnterpriseId,
//                    BuId = d.Report.BuId,
//                });

//            if (request.IsMisc)
//                query = query.Where(d => d.IsActiveMisc);
//            query = query.Where(d => d.PotentialZetoId != null);
//            query = query.Where(d => d.ZetoDescription != Constant.UAUCInsight.PotentialZeto.NonAZeto);
//            query = this.ApplyFilter(query, request);

//            var result = new PotentialZetoViolationsViewModel()
//            {
//                Total = query.Count()
//            };

//            // grouping
//            var grpQuery = query.GroupBy(d => new { d.PotentialZetoId, d.ZetoDescription, d.HasZetoImage, d.HasMiscZetoImage })
//               .Select(grp => new PotentialZetoViolationsModel()
//               {
//                   PotentialZetoId = grp.Key.PotentialZetoId,
//                   HasImage = grp.Key.HasZetoImage,
//                   IsMisc = request.IsMisc,
//                   HasMiscZetoImage = grp.Key.HasMiscZetoImage,
//                   Name = grp.Key.ZetoDescription,
//                   Total = grp.Count()
//               });

//            // Order of grouping
//            grpQuery = grpQuery.OrderByDescending(d => d.Total).ThenBy(d => d.Name);

//            if (request.Top != null) grpQuery = grpQuery.Take(request.Top.Value);

//            result.Items = grpQuery.ToList();

//            #region Fake Data
//            //var result = new List<PotentialViewModel>()
//            //{
//            //    new PotentialViewModel() {ImgUrl= "/assets/images/dashboard/icons/Potential_01.png", Name= "Work with a valid work permit (PTW) required by the job", Total= 50},
//            //    new PotentialViewModel() {ImgUrl= "/assets/images/dashboard/icons/Potential_02.png", Name= "Verify energy isolcation before work", Total= 35},
//            //    new PotentialViewModel() {ImgUrl= "/assets/images/dashboard/icons/Potential_03.png", Name= "Obtain authorisation before overriding of disabling safty critical equipment", Total= 40},
//            //}; 
//            #endregion

//            return result;
//        }
//    }
//}