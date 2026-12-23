using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class UpdateEnterpriseByTypeMenuHandler : BaseHandler, ICommandHandler<UpdateMDEnterpriseByTypeMenuCommand, bool>
    {

        public UpdateEnterpriseByTypeMenuHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateMDEnterpriseByTypeMenuCommand request)
        {
            var enterpriseQuery = unitOfWork.MDEnterpriseRepository.GetQuery(true);

            var exists = enterpriseQuery.Any(x => request.ListEnterpriseId.Contains(x.Id)
                                && x.EnterpriseByTypeMenu.ToLower().Contains(request.EnterpriseByTypeMenu.ToLower()));

            if (!exists)
            {
                var enterpriseAiscAdd = await enterpriseQuery.Where(x => request.ListEnterpriseId.Contains(x.Id))
                                            .ToListAsync();
                foreach (var enterprise in enterpriseAiscAdd)
                {
                    var newValue = string.Empty;
                    if (!string.IsNullOrEmpty(enterprise.EnterpriseByTypeMenu))
                        newValue = enterprise.EnterpriseByTypeMenu + "," + request.EnterpriseByTypeMenu;
                    else
                        newValue = request.EnterpriseByTypeMenu;

                    enterprise.EnterpriseByTypeMenu = newValue;
                }

                var enterpriseAiscRemove = await enterpriseQuery.Where(x => !request.ListEnterpriseId.Contains(x.Id)
                                                                         && x.EnterpriseByTypeMenu.ToLower().Contains(request.EnterpriseByTypeMenu.ToLower()))
                                            .ToListAsync();

                foreach (var enterprise in enterpriseAiscRemove)
                {
                    var newValue = string.Empty;
                    var enterpriseByTypeMenus = enterprise.EnterpriseByTypeMenu.Split(',').ToList();

                    if (enterpriseByTypeMenus.Any(x => x == request.EnterpriseByTypeMenu))
                    {
                        enterpriseByTypeMenus.Remove(request.EnterpriseByTypeMenu);
                        newValue = string.Join(",", enterpriseByTypeMenus);
                    }
                    else
                        newValue = null;

                    enterprise.EnterpriseByTypeMenu = newValue;
                }
            }
            else
            {
                var enterpriseIdDb = enterpriseQuery.Where(x => x.EnterpriseByTypeMenu.ToLower().Contains(request.EnterpriseByTypeMenu.ToLower()))
                    .Select(x => x.Id).ToList();

                var enterpriseIdNew = request.ListEnterpriseId.Except(enterpriseIdDb).ToList();
                if (enterpriseIdNew.Any())
                {
                    foreach (var enterprise in enterpriseQuery.Where(x => enterpriseIdNew.Contains(x.Id)).ToList())
                    {
                        var newValue = string.Empty;
                        if (!string.IsNullOrEmpty(enterprise.EnterpriseByTypeMenu))
                            newValue = enterprise.EnterpriseByTypeMenu + "," + request.EnterpriseByTypeMenu;
                        else
                            newValue = request.EnterpriseByTypeMenu;

                        enterprise.EnterpriseByTypeMenu = newValue;
                    }
                }

                var enterpriseIdRemove = enterpriseIdDb.Except(request.ListEnterpriseId).ToList();
                if (enterpriseIdRemove.Any())
                {
                    var lstEnterpriseRemove = enterpriseQuery.Where(x => enterpriseIdRemove.Contains(x.Id)).ToList();
                    foreach (var enterprise in lstEnterpriseRemove)
                    {
                        var newValue = string.Empty;
                        var enterpriseByTypeMenus = enterprise.EnterpriseByTypeMenu.Split(',').ToList();

                        if (enterpriseByTypeMenus.Any(x => x == request.EnterpriseByTypeMenu))
                        {
                            enterpriseByTypeMenus.Remove(request.EnterpriseByTypeMenu);
                            newValue = string.Join(",", enterpriseByTypeMenus);
                        }
                        else
                            newValue = null;

                        enterprise.EnterpriseByTypeMenu = newValue;
                    }
                }
            }

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
