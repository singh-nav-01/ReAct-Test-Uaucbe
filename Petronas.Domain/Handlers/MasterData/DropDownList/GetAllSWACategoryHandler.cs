using Petronas.Core.Command;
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
    public class GetAllSwaCategoryHandler : BaseHandler, ICommandHandler<GetAllSwaCategoryCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetAllSwaCategoryHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public IEnumerable<KeyValueViewModel> Execute(GetAllSwaCategoryCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllSwaCategoryCommand request)
        {
            if (!string.IsNullOrEmpty(request.HazardClassification))
            {
                var q = unitOfWork.MDSWACategoryRepository.GetQuery(false)
                .Where(c => c.Type == request.HazardClassification).OrderBy(c => c.Name);

                var result = await q.Select(e => new KeyValueViewModel
                {
                    IdGuid = e.Id,
                    Name = e.Name
                }).ToListAsync();

                return result;
            }
            else
            {
                return new List<KeyValueViewModel>();
            }
        }
    }
}