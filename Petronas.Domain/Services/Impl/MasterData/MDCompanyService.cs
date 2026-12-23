using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDCompanyService : BaseService, IMDCompanyService
    {
        public MDCompanyService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMdCompanyCommand request)
        {
             return commandProcessor.ProcessAsync<CreateMdCompanyCommand, bool>(request);
        }

        public Task<bool> DeleteByIdAsync(DeleteMdCompanyByIdCommand request)
        {
             return commandProcessor.ProcessAsync<DeleteMdCompanyByIdCommand, bool>(request);
        }

        public Task<MdCompanyViewModel> GetByIdAsync(GetByIdCommand request)
        {
             return commandProcessor.ProcessAsync<GetByIdCommand, MdCompanyViewModel>(request);
        }

        public Task<PaginatedResult<MdCompanyViewModel>> SearchAsync(SearchCommand request)
        {
             return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MdCompanyViewModel>>(request);
        }

        public Task<bool> UpdateAsync(UpdateMdCompanyCommand request)
        {
             return commandProcessor.ProcessAsync<UpdateMdCompanyCommand, bool>(request);
        }
    }
}
