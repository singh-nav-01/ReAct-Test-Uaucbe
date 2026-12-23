using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.SampleCrud;
using Petronas.Domain.ViewModel.SampleCrud;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface ISampleCrudService
    {
        Task<SampleCrudViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<SampleCrudViewModel>> SearchAsync(SampleCrudSearchCommand request);
        Task<bool> CreateAsync(SampleCrudCreateUpdateCommand request);
        Task<bool> UpdateAsync(SampleCrudUpdateCommand request);
        Task<bool> DeleteAsync(SampleDeleteByIdCommand request);
    }
}
