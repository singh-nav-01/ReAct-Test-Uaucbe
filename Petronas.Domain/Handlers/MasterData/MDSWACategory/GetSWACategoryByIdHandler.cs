using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDSWACategory;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDSWACategory
{
    public class GetSwaCategoryByIdHandler : BaseHandler, ICommandHandler<GetSwaCategoryByIdCommand, MdswaCategoryViewModel>
    {
        public GetSwaCategoryByIdHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public MdswaCategoryViewModel Execute(GetSwaCategoryByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<MdswaCategoryViewModel> ExecuteAsync(GetSwaCategoryByIdCommand request)
        {
            var result = await unitOfWork.MDSWACategoryRepository.GetQuery(true).Where(m => m.Id == request.Id)
                .Select(m => new MdswaCategoryViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    IsActive = m.IsActive,
                    Description = m.Description,
                    Type = m.Type,
                    InsertedAt = m.InsertedAt,
                    UpdatedAt = m.UpdatedAt,
                    ColorCode = m.ColorCode
                }).FirstOrDefaultAsync();

            return result;
        }
    }
}
