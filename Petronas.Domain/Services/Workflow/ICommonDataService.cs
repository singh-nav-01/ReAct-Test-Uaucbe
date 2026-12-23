using Petronas.Domain.Commands.Workflow.CommonData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Workflow
{
    public interface ICommonDataService
    {
        Task<List<string>> ListCustomImplementation(ListCustomImplementationCommand request);

    }
}
