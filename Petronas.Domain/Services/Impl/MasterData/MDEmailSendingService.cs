using Petronas.Core.Command;
using Petronas.Domain.Commands.MasterData.MDEmailSending;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDEmailSendingService : BaseService, IMDEmailSendingService
    {
        public MDEmailSendingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDEmailSendingCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDEmailSendingCommand, bool>(request);
        }

        public Task<MDEmailSendingViewModel> GetMDEmailSendingByEnterpriseID(
            GetMDEmailSendingByEnterpriseIdCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetMDEmailSendingByEnterpriseIdCommand, MDEmailSendingViewModel>(request);
        }
    }
}
