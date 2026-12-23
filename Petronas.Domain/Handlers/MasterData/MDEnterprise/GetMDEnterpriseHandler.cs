using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class GetMDEnterpriseHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDEnterpriseViewModel>
    {
        public GetMDEnterpriseHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<MDEnterpriseViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(m => m.Id == request.Id)
                .Select(m => new MDEnterpriseViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    AcronymName = m.AcronymName,
                    Description = m.Description,
                    MDEnterpriseTypeId = m.EnterpriseTypeId,
                    EnterpriseParentId = m.EnterpriseParentId,
                    EnterpriseParentName = m.EnterpriseParent.Name,
                    IsActive = m.IsActive,
                    IsTenantCare = m.IsTenantCare
                })
                .FirstOrDefaultAsync();

            return result;
        }
    }
}
