using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData.CompulsorySetting;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.CompulsorySetting
{
    public class GetCompulsorySettingByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDCompulsorySettingViewModel>
    {
        public GetCompulsorySettingByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<MDCompulsorySettingViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var compulsorySetting = await unitOfWork.MDCompulsorySettingRepository.GetQuery(true)
                                .Where(x => x.Id == request.Id)
                                .FirstOrDefaultAsync();

            return compulsorySetting != null ? new MDCompulsorySettingViewModel
            {
                Id = compulsorySetting.Id,
                Name = compulsorySetting.Name,
                Type = !string.IsNullOrEmpty(compulsorySetting.Type) ? compulsorySetting.Type.Split(',').ToList() : new List<string>(),
                IsCompulsory = compulsorySetting.IsCompulsory,
                UpdatedAt = compulsorySetting.UpdatedAt,
                UpdatedBy = compulsorySetting.UpdatedBy.DisplayName,
                IsActive = compulsorySetting.IsActive,
                LastUpdateAt = compulsorySetting.UpdatedAt.ToString("dd MMM yyyy h:mm tt")
            } : null;
        }
    }
}
