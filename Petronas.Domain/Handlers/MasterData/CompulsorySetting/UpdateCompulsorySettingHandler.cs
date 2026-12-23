using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using Petronas.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.CompulsorySetting
{
    public class UpdateCompulsorySettingHandler : BaseHandler, ICommandHandler<UpdateCompulsorySettingCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public UpdateCompulsorySettingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(UpdateCompulsorySettingCommand request)
        {
            var enterpriseSelectedId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var enterprise = GlobalStaticCache.ListEnterprises.FirstOrDefault(x => x.Id == enterpriseSelectedId);

            var compulsorySettingQuery = unitOfWork.MDCompulsorySettingRepository.GetQuery(true);
            var exists = false;
            var lstEnterpriseByEnterpriseParentId = new List<Guid>();

            if (enterprise.EnterpriseTypeName == Constant.EnterpriseType.OPU)
            {
                exists = compulsorySettingQuery.Any(x => x.Name == request.Name
                                    && x.Id != request.Id
                                    && x.EnterpriseId == enterpriseSelectedId);
            }
            else
            {
                lstEnterpriseByEnterpriseParentId = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseSelectedId);

                exists = compulsorySettingQuery.Any(x => x.Name == request.Name
                                    && x.Id != request.Id
                                    && x.EnterpriseId.HasValue
                                    && lstEnterpriseByEnterpriseParentId.Contains(x.EnterpriseId.Value));
            }

            if (exists)
            {
                var compulsorySettingSelected = compulsorySettingQuery.FirstOrDefault(x => x.Name == request.Name
                                                && x.Id == request.Id
                                                && x.EnterpriseId == enterpriseSelectedId);

                if (compulsorySettingSelected != null)
                {
                    compulsorySettingSelected.Type = request.Type != null ? string.Join(",", request.Type) : null;
                    compulsorySettingSelected.IsCompulsory = request.IsCompulsory;

                    unitOfWork.MDCompulsorySettingRepository.Update(compulsorySettingSelected);
                }
                else
                {
                    CreateCompulsorySetting(request, enterpriseSelectedId);
                }

                if (lstEnterpriseByEnterpriseParentId.Any())
                {
                    var lstCompulsorySettingChild = compulsorySettingQuery.Where(x => x.Name == request.Name
                                                    && x.Id != request.Id
                                                    && x.EnterpriseId.HasValue
                                                    && lstEnterpriseByEnterpriseParentId.Contains(x.EnterpriseId.Value));

                    var lstCompulsorySettingEnterpriseId = lstCompulsorySettingChild
                                                        .Select(x => x.EnterpriseId.Value)
                                                        .ToList();

                    var lstEnterpriseId = lstEnterpriseByEnterpriseParentId
                                            .Intersect(lstCompulsorySettingEnterpriseId);

                    foreach (var item in lstCompulsorySettingChild.Where(x => lstEnterpriseId.Contains(x.EnterpriseId.Value)))
                    {
                        item.Type = request.Type != null ? string.Join(",", request.Type) : null;
                        item.IsCompulsory = request.IsCompulsory;

                        unitOfWork.MDCompulsorySettingRepository.Update(item);
                    }
                }
            }
            else
            {
                CreateCompulsorySetting(request, enterpriseSelectedId);
            }

            await unitOfWork.SaveChangesAsync();
            return true;
        }

        private void CreateCompulsorySetting(UpdateCompulsorySettingCommand request, Guid enterpriseId)
        {
            var entity = new Model.Entities.MDCompulsorySetting
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Type = request.Type != null ? string.Join(",", request.Type) : null,
                IsCompulsory = request.IsCompulsory,
                IsActive = true,
                EnterpriseId = enterpriseId
            };

            unitOfWork.MDCompulsorySettingRepository.Add(entity);
        }
    }
}
