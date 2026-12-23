using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDAccessRight
{
    public class GetMDAccessRightHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDAccessRightViewModel>
    {
        public GetMDAccessRightHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<MDAccessRightViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;

            var viewModel = await unitOfWork.MDAccessRightRepository.GetQuery(true)
                .Where(s => s.Id == id)
                .Select(e => new MDAccessRightViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Sequence = e.Sequence,
                    Category = e.Category,
                    Description = e.Description,
                    UpdatedAt = e.UpdatedAt,
                    UpdatedBy = e.UpdatedBy.DisplayName,
                    IsActive = e.IsActive,
                })
                .FirstOrDefaultAsync();

            return viewModel;
        }
    }
}