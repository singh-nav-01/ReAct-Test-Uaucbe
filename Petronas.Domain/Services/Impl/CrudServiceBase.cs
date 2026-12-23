using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class CrudServiceBase<TViewModel, TCreateCommand, TUpdateCommand, TSearchCommand> : BaseService, ICrudServiceBase<TViewModel, TCreateCommand, TUpdateCommand, TSearchCommand>
       where TViewModel : BaseViewModelWithoutDataContract
       where TCreateCommand : ICommand
       where TUpdateCommand : ICommand
       where TSearchCommand : ICommand
    {
        public CrudServiceBase(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<TViewModel> CreateAsync(TCreateCommand request)
        {
            return commandProcessor.ProcessAsync<TCreateCommand, TViewModel>(request);
        }

        public Task<TViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, TViewModel>(request);
        }

        public Task<PaginatedResult<TViewModel>> SearchAsync(TSearchCommand request)
        {
            return commandProcessor.ProcessAsync<TSearchCommand, PaginatedResult<TViewModel>>(request);
        }

        public Task<TViewModel> UpdateAsync(TUpdateCommand request)
        {
            return commandProcessor.ProcessAsync<TUpdateCommand, TViewModel>(request);
        }

        public Task<TViewModel> DeleteAsync(DeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteByIdCommand, TViewModel>(request);
        }
    }
}
