using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using Petronas.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.CompulsorySetting
{
    public class CreateCompulsorySettingHandler : BaseHandler, ICommandHandler<CreateCompulsorySettingCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public CreateCompulsorySettingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(CreateCompulsorySettingCommand request)
        {
            var enterpriseSelectedId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var lstEnterpriseTemp = new List<Guid>()
            {
                enterpriseSelectedId
            };

            var lstEnterpriseParentId = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseSelectedId);

            if (lstEnterpriseParentId.Any())
                lstEnterpriseTemp.AddRange(lstEnterpriseParentId);

            var exists = await unitOfWork.MDCompulsorySettingRepository.GetQuery(true).AnyAsync(x => x.Name == request.Name
                                      && x.EnterpriseId.HasValue
                                      && lstEnterpriseTemp.Contains(x.EnterpriseId.Value));

            if (exists)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The Compulsory Setting Field already exists.");
            }

            var entity = new Model.Entities.MDCompulsorySetting
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Type = request.Type != null ? string.Join(",", request.Type) : null,
                IsCompulsory = request.IsCompulsory,
                IsActive = true,
                EnterpriseId = enterpriseSelectedId
            };

            unitOfWork.MDCompulsorySettingRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
