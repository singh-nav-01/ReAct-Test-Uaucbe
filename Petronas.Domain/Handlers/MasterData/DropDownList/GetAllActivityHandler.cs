using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetAllActivityHandler : BaseHandler, ICommandHandler<GetAllActivityCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetAllActivityHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
          base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public IEnumerable<KeyValueViewModel> Execute(GetAllActivityCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllActivityCommand request)
        {
            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.UAUCReportId.HasValue)
            {
                var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId.Value);

                if (uaucReport != null)
                {
                    mdEnterpriseId = uaucReport.MDEnterpriseId;
                }
            }

            var query = unitOfWork.MDActivityRepository.GetQuery()
                .Where(x => x.MDEnterpriseId == mdEnterpriseId).OrderBy(c => c.Name);

            var result = await query.Select(m => new KeyValueViewModel
            {
                IdGuid = m.Id,
                Name = m.Name
            }).ToListAsync();
            return result;
        }
    }
}
