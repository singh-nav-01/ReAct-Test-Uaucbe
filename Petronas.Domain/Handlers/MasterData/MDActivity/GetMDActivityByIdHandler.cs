using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDActivity
{
    public class GetActivityHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDActivityViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetActivityHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<MDActivityViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;

            var viewModel = await unitOfWork.MDActivityRepository.GetQuery(true)
                .Where(s => s.Id == id)
                .Select(m => new MDActivityViewModel
                {
                    Id = m.Id,
                    Activity = m.Name,
                    TypeLevel = m.TypeLevel,
                    Description = m.Description,
                    UpdatedAt = m.UpdatedAt,
                    UpdatedBy = m.UpdatedBy.DisplayName,
                    IsActive = m.IsActive
                })
                .FirstOrDefaultAsync();

            return viewModel;
        }
    }
}
