using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDFindingCategory;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFindingCategory
{
    public class CreateMdFindingCategoryHandler : BaseHandler, ICommandHandler<CreateMDFindingCategoryCommand, bool>
    {
        #region Constructor

        public CreateMdFindingCategoryHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        #endregion

        #region Methods

        public bool Execute(CreateMDFindingCategoryCommand request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Execute command to create finding category master data into system.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual async Task<bool> ExecuteAsync(CreateMDFindingCategoryCommand request)
        {
            var findingCategoryRepository = unitOfWork.MDFindingCategoryRepository;

            // validate
            var exist = await findingCategoryRepository.GetQuery().AnyAsync(x => x.Name == request.Name);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The finding category name already exists.");
            }
            var entity = new Petronas.Model.Entities.MDFindingCategory();
            entity.Id = Guid.NewGuid();
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.IsActive = request.IsActive;
            entity.RequireLeastOneActionItem = request.RequireLeastOneActionItem;
            entity.ForOtherModules = request.ForOtherModules;
            entity.ForUAUC = request.ForUaUc;

            findingCategoryRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        #endregion
    }
}