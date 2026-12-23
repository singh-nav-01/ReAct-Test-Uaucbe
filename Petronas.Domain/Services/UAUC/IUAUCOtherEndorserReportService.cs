using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IUaucOtherEndorserReportService
    {
        Task<PaginatedResult<UaucOtherEndorserReportViewModel>> SearchAsync(SearchUAUCOtherEndorserReportCommand request);
        Task<bool> CreateAsync(CreateUAUCOtherEndorserReportCommand request);
        Task<bool> DeleteAsync(DeleteUAUCOtherEndorserReportByIdCommand request);
    }
}
