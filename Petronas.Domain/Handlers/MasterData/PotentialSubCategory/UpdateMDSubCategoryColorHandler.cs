using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UpdateMDSubCategoryColorHandler : BaseHandler, ICommandHandler<UpdatePotentialSubCategoryCommand, bool>
    {
        public UpdateMDSubCategoryColorHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdatePotentialSubCategoryCommand request)
        {
            var potentialSubCategoryItem = unitOfWork.PotentialSubCategoryRepository.GetById(request.Id);
            if (potentialSubCategoryItem == null)
                throw new ArgumentException(Constant.ErrorFromServer + "The Potential Sub Category does not exist.");

            potentialSubCategoryItem.ColorCode = request.ColorCode;

            unitOfWork.PotentialSubCategoryRepository.Update(potentialSubCategoryItem);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
