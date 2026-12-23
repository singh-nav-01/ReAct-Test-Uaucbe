using Petronas.Domain.Commands.MasterData.MDLocationType;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IMDLocationTypeService
    {
        Task<bool> CreateUpdateAsync(CreateUpdateMDLocationTypeCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetLocationTypesForSelectionAsync(GetLocationTypesCommand request);
    }
}
