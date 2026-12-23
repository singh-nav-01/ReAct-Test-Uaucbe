using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetVendorByEnterpriseHandler : BaseHandler, ICommandHandler<GetVendorByEnterpriseCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetVendorByEnterpriseHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public IEnumerable<KeyValueViewModel> Execute(GetVendorByEnterpriseCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetVendorByEnterpriseCommand request)
        {
            var usersByEnterprise = unitOfWork.UserRepository.GetQuery()
                                    .Where(u => u.MDEnterpriseUserMappings.Any(eu => eu.MDEnterpriseId == request.MdEnterpriseId));

            var result = await usersByEnterprise.Where(u => u.Roles
                    .Any(m => m.Role.Name == Constant.UserRole.UAUCVendor))
                    .Select(x => new KeyValueViewModel
                    {
                        Id = x.Id.ToString(),
                        IdGuid = x.Id,
                        Name = x.DisplayName
                    })
                    .Distinct()
                    .ToListAsync();
            return result;
        }
    }
}
