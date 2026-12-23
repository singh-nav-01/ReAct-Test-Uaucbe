using Petronas.Core.Command;
using Petronas.Core.Common;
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
    public class GetAllOrganizationHandler : BaseHandler, ICommandHandler<GetAllOrganizationCommand, IEnumerable<KeyValueViewModel>>
    {
        #region Constructor

        private readonly IApplicationSignInManager _signInManager;

        public GetAllOrganizationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        #endregion

        public IEnumerable<KeyValueViewModel> Execute(GetAllOrganizationCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllOrganizationCommand request)
        {
            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.UAUCReportId.HasValue && request.UAUCReportId != Guid.Empty)
            {
                var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId.Value);
                if (uaucReport != null)
                {
                    mdEnterpriseId = uaucReport.MDEnterpriseId;
                }
            }

            var organization = unitOfWork.MDOrganizationRepository.GetQuery(true)
                .Where(o => o.MDEnterpriseId == mdEnterpriseId && o.OrganizationStatus == Constant.STATUS_ACTIVE);

            var result = await organization.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).OrderBy(e => e.Name).ToListAsync();

            return result;
        }
    }
}
