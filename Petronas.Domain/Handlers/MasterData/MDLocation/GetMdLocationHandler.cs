using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class GetMdLocationHandler : BaseHandler, ICommandHandler<GetByIdCommand, MdLocationViewModel>
    {
        public GetMdLocationHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<MdLocationViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;

            var viewModel = await unitOfWork.MDLocationRepository.GetQuery(true)
                .Where(s => s.Id == id)
                .Select(m => new MdLocationViewModel
                {
                    Id = m.Id,
                    AcronymName = m.AcronymName,
                    Description = m.Description,
                    EmailTenantCare = m.EmailTenantCare,
                    Name = m.Name,
                    LocationTypeId = m.LocationTypeId,
                    IsPerformanceReportRequired = m.IsPerformanceReportRequired,
                    ParentLocationId = m.LocationParentId,
                    ParentLocationName = m.LocationParentId.HasValue ? m.LocationParent.Name : string.Empty,
                    LocationTypeName = m.LocationType.Name,
                    OpuName = m.MDEnterprise != null ? m.MDEnterprise.Name : null,
                    IsActive = m.IsActive,
                    IsOnShore = m.IsOnShore,
                    IsHideForUAUC = m.IsHideForUAUC,
                    MDEnterprisePdtId = m.MDEnterprisePdtId,
                    IsProcessArea = m.IsProcessArea,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    MDEnterpriseId = m.MDEnterpriseId
                })
                .FirstOrDefaultAsync();
            if (viewModel != null)
            {
                viewModel.IsLowestLevel =
                    !unitOfWork.MDLocationRepository.GetQuery().Any(t => t.LocationParentId == request.Id);
            }

            return viewModel;
        }
    }
}
