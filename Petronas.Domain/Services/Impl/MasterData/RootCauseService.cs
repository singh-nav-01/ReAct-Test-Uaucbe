using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.RootCause;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class RootCauseService : BaseService, IRootCauseService
    {
        public RootCauseService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }


        public Task<IEnumerable<RootCauseModel>> GetRootCauseAsync(GetRootCauseCommand request)
        {
            return commandProcessor.ProcessAsync<GetRootCauseCommand, IEnumerable<RootCauseModel>>(request);
        }

        public Task<bool> CreateUpdateRootCauseAsync(RootCauseModel cmd)
        {
            return commandProcessor.ProcessAsync<RootCauseModel, bool>(cmd);
        }

        public Task<PaginatedResult<RootCauseModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<RootCauseModel>>(request);
        }

        public Task<bool> DeleteAsync(DeleteRootCauseByIdCommand cmd)
        {
            return commandProcessor.ProcessAsync<DeleteRootCauseByIdCommand, bool>(cmd);
        }
    }
}
