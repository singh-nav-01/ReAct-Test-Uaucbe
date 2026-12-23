using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetResumptionAuthorityByLocationHandler : BaseHandler,
        ICommandHandler<GetResumptionAuthorityByLocationCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetResumptionAuthorityByLocationHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public IEnumerable<KeyValueViewModel> Execute(GetResumptionAuthorityByLocationCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetResumptionAuthorityByLocationCommand request)
        {
            var roleId = await unitOfWork.RoleRepository.GetQuery(t => t.Name == Constant.UserRole.UAUCResumptionAuthority)
                .Select(t => t.Id).FirstOrDefaultAsync();
            var q = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(true)
                .Where(a => a.RoleGroupProperty.MDLocationId == request.MdLocationId &&
                            a.RoleGroupProperty.RoleId == roleId && a.User.IsActive);

            var data = await q.Select(t => new { t.UserId, t.User.DisplayName, t.User.Email, t.RoleGroupProperty.MDEnterpriseId }).ToListAsync();

            var result = data.GroupBy(t => t.UserId).Select(t =>
                new KeyValueViewModel
                {
                    Id = t.Key.ToString(),
                    IdGuid = t.Key,
                    Name = t.Select(u => u.DisplayName).FirstOrDefault(),
                    EmailUser = t.Select(u => u.Email).FirstOrDefault(),
                    AdditionId = UaucFunctionHelper.GetUserDepartmentId(unitOfWork, t.Select(x => x.UserId).FirstOrDefault(), t.Select(x => x.MDEnterpriseId).FirstOrDefault())
                }).ToList();

            return result;
        }
    }
}