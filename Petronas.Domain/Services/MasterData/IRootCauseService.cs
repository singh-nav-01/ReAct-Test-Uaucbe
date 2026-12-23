using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.RootCause;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IRootCauseService
    {
        Task<IEnumerable<RootCauseModel>> GetRootCauseAsync(GetRootCauseCommand request);
        Task<bool> CreateUpdateRootCauseAsync(RootCauseModel cmd);
        Task<PaginatedResult<RootCauseModel>> SearchAsync(SearchCommand request);
        Task<bool> DeleteAsync(DeleteRootCauseByIdCommand cmd);
    }
}
