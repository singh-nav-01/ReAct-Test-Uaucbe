using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.CommonData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.CommonData
{
    public class ListCustomImplementationHandler : BaseHandler, ICommandHandler<ListCustomImplementationCommand, List<string>>
    {
        public ListCustomImplementationHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<List<string>> ExecuteAsync(ListCustomImplementationCommand request)
        {
            var implementations = new List<string>
            {
                "Implementation.Custom1",
                "Implementation.Custom2",
                "Implementation.Custom3",
                "Implementation.Custom4",
                "Implementation.Custom5"
            };
            return implementations;
        }
    }
}
