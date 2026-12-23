using Petronas.Domain.Commands.MasterData.Enumeration;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IEnumerationService
    {
        Task<IEnumerable<KeyValueViewModel>> GetEnumerationItemsForSelectionAsync(GetEnumerationItemsCommand request);
    }
}
