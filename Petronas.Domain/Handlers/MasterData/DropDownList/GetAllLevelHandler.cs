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
    public class GetAllLevelHandler : BaseHandler, ICommandHandler<GetAllLevelCommand, IEnumerable<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetAllLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public IEnumerable<KeyValueViewModel> Execute(GetAllLevelCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllLevelCommand request)
        {
            var enumLevelId = await unitOfWork.EnumerationRepository.GetQuery()
                .Where(e => e.Name == Constant.Enumeration.Level).Select(x => x.Id).FirstOrDefaultAsync();
            var query = unitOfWork.EnumerationItemRepository.GetQuery().Where(e => e.EnumerationId == enumLevelId).OrderBy(x => x.Name);

            var result = await query.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).ToListAsync();

            return result;
        }
    }
}
