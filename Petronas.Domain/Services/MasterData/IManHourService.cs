using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IManHourService
    {
        Task<PaginatedResult<ManHourViewModel>> SearchAsync(SearchManHourCommand request);
        Task<UploadManHourViewModel> UploadAsync(UploadManHourCommand request);
    }
}
