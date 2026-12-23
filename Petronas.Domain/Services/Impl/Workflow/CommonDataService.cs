using Petronas.Core.Command;
using Petronas.Domain.Commands.Workflow.CommonData;
using Petronas.Domain.Services.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Workflow
{
    public class CommonDataService : BaseService, ICommonDataService
    {
        public CommonDataService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<string>> ListCustomImplementation(ListCustomImplementationCommand request)
        {
            return commandProcessor.ProcessAsync<ListCustomImplementationCommand, List<string>>(request);
        }
    }
}
