using Petronas.Core.Command;
using Petronas.Core.Common;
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
    public class GetAllSponsoringDepartmentHandler : BaseHandler, ICommandHandler<GetAllSponsoringDepartmentCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetAllSponsoringDepartmentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllSponsoringDepartmentCommand request)
        {
            Guid enterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request != null && request.EnterpriseId.HasValue && request.EnterpriseId != Guid.Empty)
                enterpriseId = request.EnterpriseId.Value;

            if (request != null && request.UAUCReportId.HasValue && request.UAUCReportId != Guid.Empty)
            {
                var enterpriseIdOfReport = unitOfWork.UAUCReportRepository.GetQueryById(request.UAUCReportId.Value)
                    .Select(d => d.MDEnterpriseId)
                    .FirstOrDefault();
                if (enterpriseIdOfReport != Guid.Empty)
                    enterpriseId = enterpriseIdOfReport;
            }

            var result = unitOfWork.MDLocationRepository.GetQuery(false)
               .Where(c => c.MDEnterpriseId == enterpriseId && c.LocationType.Name.Equals(Constant.LocationType.Department))
               .OrderBy(c => c.Name)
               .Select(e => new KeyValueViewModel
               {
                   IdGuid = e.Id,
                   Name = e.Name
               })
               .ToList();

            return result;
        }
    }
}