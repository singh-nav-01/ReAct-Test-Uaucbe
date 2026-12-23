using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{

    public interface ICrudServiceBase<TViewModel, TCreateCommand, TUpdateCommand, TSearchCommand>
       where TViewModel : BaseViewModelWithoutDataContract
       where TCreateCommand : ICommand
       where TUpdateCommand : ICommand
       where TSearchCommand : ICommand
    {
        Task<TViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<TViewModel>> SearchAsync(TSearchCommand request);
        Task<TViewModel> CreateAsync(TCreateCommand request);
        Task<TViewModel> UpdateAsync(TUpdateCommand request);
        Task<TViewModel> DeleteAsync(DeleteByIdCommand request);
    }
}
