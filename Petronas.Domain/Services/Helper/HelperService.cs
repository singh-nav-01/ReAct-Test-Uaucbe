using System.Threading.Tasks;
using Petronas.Core.Command;
using Petronas.Domain.Commands.Helper;
using Petronas.Domain.Services.Impl;
using Petronas.Domain.ViewModel.Breadcrumb;

namespace Petronas.Domain.Services.Helper
{
    public class HelperService : BaseService, IHelperService
    {
        public HelperService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<BreadscrumbResultViewModel> GenerateBreadscrumb(GenerateBreadscrumbCommand request)
        {
            return commandProcessor.ProcessAsync<GenerateBreadscrumbCommand, BreadscrumbResultViewModel>(request);
        }
    }
}
