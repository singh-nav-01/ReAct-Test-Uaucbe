using Petronas.Domain.Commands.MasterData.MDEmailSending;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDEmailSendingService
    {
        Task<bool> CreateAsync(CreateMDEmailSendingCommand request);
        Task<MDEmailSendingViewModel> GetMDEmailSendingByEnterpriseID(GetMDEmailSendingByEnterpriseIdCommand request);
    }
}
