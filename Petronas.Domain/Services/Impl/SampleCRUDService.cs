using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.SampleCrud;
using Petronas.Domain.ViewModel.SampleCrud;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class SampleCrudService : BaseService, ISampleCrudService
    {
        public SampleCrudService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<SampleCrudViewModel>> SearchAsync(SampleCrudSearchCommand request)
        {
            return commandProcessor.ProcessAsync<SampleCrudSearchCommand, PaginatedResult<SampleCrudViewModel>>(request);
        }

        public Task<bool> CreateAsync(SampleCrudCreateUpdateCommand request)
        {
            return commandProcessor.ProcessAsync<SampleCrudCreateUpdateCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(SampleCrudUpdateCommand request)
        {
            return commandProcessor.ProcessAsync<SampleCrudUpdateCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(SampleDeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<SampleDeleteByIdCommand, bool>(request);
        }

        public Task<SampleCrudViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, SampleCrudViewModel>(request);
        }
    }
}
