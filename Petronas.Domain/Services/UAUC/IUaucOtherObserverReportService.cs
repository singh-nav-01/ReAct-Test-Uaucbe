using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IUaucOtherObserverReportService
    {
        Task<PaginatedResult<UaucOtherObserverViewModel>> SearchAsync(SearchOtherObserverCommand request);
        Task<bool> CreateAsync(CreateOtherObserverReportCommand request);
        Task<bool> DeleteAsync(DeleteOtherObserverCommand request);
    }
}
