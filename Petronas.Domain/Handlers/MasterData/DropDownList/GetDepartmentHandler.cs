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
    public class GetDepartmentHandler : BaseHandler, ICommandHandler<GetDepartmentCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetDepartmentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public IEnumerable<KeyValueViewModel> Execute(GetDepartmentCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetDepartmentCommand request)
        {
            Guid mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var q = unitOfWork.MDLocationRepository.GetQuery(false)
               .Where(c => c.LocationType.Name.Equals(Constant.LocationType.Department)
               && c.MDEnterpriseId == mdEnterpriseId).OrderBy(c => c.Name);

            var result = await q.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).ToListAsync();

            return result;
        }
    }
}
