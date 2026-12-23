using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDFindingCategory;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFindingCategory
{
    public class GetFindingCategoryHandler : BaseHandler, ICommandHandler<GetFindingCategoryByIdCommand, MDFindingCategoryViewModel>
    {
        public GetFindingCategoryHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public MDFindingCategoryViewModel Execute(GetFindingCategoryByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<MDFindingCategoryViewModel> ExecuteAsync(GetFindingCategoryByIdCommand request)
        {
            var result = await unitOfWork.MDFindingCategoryRepository.GetQuery(true).Where(m => m.Id == request.Id)
                .Select(m => new MDFindingCategoryViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    IsActive = m.IsActive,
                    Description = m.Description,
                    Sequence = m.Sequence,
                    InsertedAt = m.InsertedAt,
                    UpdatedAt = m.UpdatedAt,
                    RequireLeastOneActionItem = m.RequireLeastOneActionItem,
                    ForOtherModules = m.ForOtherModules,
                    ForUAUC = m.ForUAUC
                }).FirstOrDefaultAsync();

            return result;
        }
    }
}
