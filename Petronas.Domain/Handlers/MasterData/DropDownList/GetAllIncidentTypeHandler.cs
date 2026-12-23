using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetAllIncidentTypeHandler : BaseHandler, ICommandHandler<GetAllIncidentTypeCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetAllIncidentTypeHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllIncidentTypeCommand request)
        {
            var q = unitOfWork.UAUCIncidentRepository.GetQuery().Where(z => !String.IsNullOrEmpty(z.IncidentType))
                          .Select(x => x.IncidentType).Distinct().ToList();

            var incTypes = String.Join(",", q).Split(',').Where(x => !string.IsNullOrEmpty(x)).ToList();
            var incidentTypes = incTypes.Select(x => x.Trim()).Distinct().OrderBy(x => x).ToList();

            var result = incidentTypes.Select(e => new KeyValueViewModel
            {
                Id = e,
                Name = e
            }).ToList();

            return result;
        }
    }
}