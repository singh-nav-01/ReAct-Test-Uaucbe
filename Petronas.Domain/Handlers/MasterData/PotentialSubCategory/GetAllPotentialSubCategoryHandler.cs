using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetAllPotentialSubCategoryHandler : BaseHandler, ICommandHandler<GetAllPotentialSubCategoryCommand, List<PotentialSubCategoryViewModel>>
    {
        public GetAllPotentialSubCategoryHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<List<PotentialSubCategoryViewModel>> ExecuteAsync(GetAllPotentialSubCategoryCommand request)
        {
            var result = unitOfWork.PotentialSubCategoryRepository.GetQuery()
                .Select(x => new PotentialSubCategoryViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    ColorCode = x.ColorCode,
                })
                .OrderBy(d => d.Name)
                .ToList();

            return result;
        }
    }
}
