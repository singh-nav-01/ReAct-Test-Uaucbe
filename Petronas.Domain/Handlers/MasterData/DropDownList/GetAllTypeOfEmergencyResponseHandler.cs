using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetAllTypeOfEmergencyResponseHandler : BaseHandler, ICommandHandler<GetAllTypeOfEmergencyResponseCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetAllTypeOfEmergencyResponseHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllTypeOfEmergencyResponseCommand request)
        {
            var results = unitOfWork.MDTypeOfEmergencyResponseRepository.GetQuery()
                 .Select(e => new KeyValueViewModel
                 {
                     IdGuid = e.Id,
                     Id = e.Id.ToString(),
                     Name = e.Name
                 })
                 .OrderBy(x => x.Name)
                 .ToList();

            return results;

        }
    }
}