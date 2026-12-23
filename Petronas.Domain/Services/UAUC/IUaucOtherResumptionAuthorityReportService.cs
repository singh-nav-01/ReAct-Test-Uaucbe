using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUC
{
    public interface IUaucOtherResumptionAuthorityReportService
    {
        Task<PaginatedResult<UaucReportOtherResumptionAuthorityViewModel>> SearchAsync(SearchUAUCReportOtherResumptionAuthorityCommand request);
        Task<bool> CreateAsync(CreateUAUCReportOtherResumptionAuthorityCommand request);
        Task<bool> DeleteAsync(DeleteUAUCReportOtherResumptionAuthorityByIdCommand request);
    }
}
