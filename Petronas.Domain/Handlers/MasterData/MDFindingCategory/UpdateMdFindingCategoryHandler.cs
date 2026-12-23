using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDFindingCategory;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFindingCategory
{
    public class UpdateMdFindingCategoryHandler : BaseHandler, ICommandHandler<UpdateMDFindingCategoryCommand, bool>
    {
        #region Methods

        public UpdateMdFindingCategoryHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        #endregion

        #region Methods

        public bool Execute(UpdateMDFindingCategoryCommand request)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Execute edit finding category action.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> ExecuteAsync(UpdateMDFindingCategoryCommand request)
        {
            var entity = await unitOfWork.MDFindingCategoryRepository.GetQuery().FirstOrDefaultAsync(m => m.Id == request.Id);
            if (entity == null) return false;  //no entity found

            //update data
            entity.Name = request.Name;
            entity.Description = request.Name;
            entity.IsActive = request.IsActive;
            entity.RequireLeastOneActionItem = request.RequireLeastOneActionItem;
            entity.ForOtherModules = request.ForOtherModules;
            entity.ForUAUC = request.ForUAUC;

            unitOfWork.MDFindingCategoryRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion
    }
}