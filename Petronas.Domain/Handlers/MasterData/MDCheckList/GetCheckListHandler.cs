using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.MobileControls;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class GetCheckListHandler : BaseHandler, ICommandHandler<GetByIdCommand, CheckListViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public CheckListViewModel Execute(GetByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<CheckListViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;

            var viewModel = await unitOfWork.MDCheckListRepository.GetQuery(true)
                .Where(s => s.Id == id)
                .Select(m => new CheckListViewModel
                {
                    Id = m.Id,
                    CheckList = m.Name,
                    Type = m.Type,
                    TypeLevel = m.TypeLevel,
                    Description = m.Description,
                    UpdatedAt = m.UpdatedAt,
                    UpdatedBy = m.UpdatedBy.DisplayName,
                    IsActive = m.IsActive,
                    ParentId = m.ParentId,
                    ColorCode = m.ColorCode,
                    ParentName = m.Parent.Name,
                    VelestoCategory = m.VelestoCategory,
                    SapuraEnergyCategory = m.SapuraEnergyCategory
                })
                .FirstOrDefaultAsync();

            if (viewModel != null)
            {
                if (!string.IsNullOrEmpty(viewModel.SapuraEnergyCategory))
                    viewModel.ListSapuraCategory = viewModel.SapuraEnergyCategory.Split(';').ToList();

                if (!string.IsNullOrEmpty(viewModel.VelestoCategory))
                    viewModel.ListVelestoCategory = GetListVelestoCategory(viewModel.VelestoCategory);
            }

            return viewModel;

        }
        public List<VelestoModel> GetListVelestoCategory(string velestoCategory)
        {
            var lstSapuraParse = JsonConvert.DeserializeObject<List<VelestoParseModel>>(velestoCategory);

            var lstSapura = lstSapuraParse.Select(x => new VelestoModel()
            {
                VelestoName = x.VelestoName,
                ListSubVelestoCategory = x.ListSubVelestoCategory.Split(';').ToList()
            }).ToList();

            return lstSapura;
        }
    }
}
