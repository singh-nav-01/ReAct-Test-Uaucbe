using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class GetListMDEnterpriseByNameHandler : BaseHandler, ICommandHandler<GetListEnterpriseByNameCommand, MDListEnterpriseIdViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetListMDEnterpriseByNameHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<MDListEnterpriseIdViewModel> ExecuteAsync(GetListEnterpriseByNameCommand request)
        {
            var showDashboard = Convert.ToBoolean(ConfigurationManager.AppSettings["ShowDashboardWithUpstream"]);

            var enterpriseParentId = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(t => t.Name.Equals(request.OpuNameParent)).Select(m => m.Id).FirstOrDefaultAsync();

            var lstEnterpriseIds = new List<Guid>()
            {
                enterpriseParentId
            };

            var model = await GetChildEnterprise(lstEnterpriseIds, enterpriseParentId);

            if (showDashboard)
            {
                model.ShowDashboardWithUpstream = true;
            }

            return model;
        }

        private async Task<MDListEnterpriseIdViewModel> GetChildEnterprise(List<Guid> lstOpuIds,
            Guid ParentId)
        {
            var lstChildId = unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(l => l.EnterpriseParentId.HasValue && l.EnterpriseParentId == ParentId)
                .Select(t => t.Id)
                .ToList();

            if (lstChildId.Any())
            {
                foreach (var child in lstChildId)
                {
                    lstOpuIds.Add(child);
                    ParentId = child;
                    await GetChildEnterprise(lstOpuIds, child);
                }
            }

            return new MDListEnterpriseIdViewModel()
            {
                ShowDashboardWithUpstream = false,
                ListEnterpriseId = lstOpuIds
            };

        }
    }
}
