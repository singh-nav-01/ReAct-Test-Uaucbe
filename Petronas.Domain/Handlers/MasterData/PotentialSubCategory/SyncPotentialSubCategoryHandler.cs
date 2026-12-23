using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Model.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.ManageSubCategoryColor
{
    public class SyncPotentialSubCategoryHandler : BaseHandler, ICommandHandler<SyncPotentialSubCategoryCommand, bool>
    {
        public SyncPotentialSubCategoryHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(SyncPotentialSubCategoryCommand request)
        {
            //var queryLopcCategory = unitOfWork.UAUCAnalyticSubcategoryRepository.GetQuery(x => !string.IsNullOrEmpty(x.LopcCategory)).Select(d => d.LopcCategory).Distinct();
            var queryLopcSubcategory = unitOfWork.UAUCAnalyticSubcategoryRepository.GetQuery(x => !string.IsNullOrEmpty(x.LopcSubcategories)).Select(d => d.LopcSubcategories).Distinct();
            var queryFireCategory = unitOfWork.UAUCAnalyticSubcategoryRepository.GetQuery(x => !string.IsNullOrEmpty(x.FireCategory)).Select(d => d.FireCategory).Distinct();
            var queryFireCause = unitOfWork.UAUCAnalyticSubcategoryRepository.GetQuery(x => !string.IsNullOrEmpty(x.FireCauses)).Select(d => d.FireCauses).Distinct();

            var newSubCategoryNames = queryLopcSubcategory.Concat(queryFireCategory).Concat(queryFireCause).Distinct().Where(d => d != "Other" && d != "Others").ToList();
            var oldSubCategoryNames = unitOfWork.PotentialSubCategoryRepository.GetQuery().Select(d => d.Name).ToList();

            var lstAddSubCategoryNames = newSubCategoryNames.Except(oldSubCategoryNames).ToList();
            var lstDeleteSubCategoryNames = oldSubCategoryNames.Except(newSubCategoryNames).ToList();

            if (lstAddSubCategoryNames.Any())
            {
                foreach (var subCategoryName in lstAddSubCategoryNames)
                {
                    var subCategoryItem = new PotentialSubCategory
                    {
                        Name = subCategoryName,
                    };

                    unitOfWork.PotentialSubCategoryRepository.Add(subCategoryItem);
                }
            }
            if (lstDeleteSubCategoryNames.Any())
                unitOfWork.PotentialSubCategoryRepository.Delete(d => lstDeleteSubCategoryNames.Contains(d.Name));

            unitOfWork.SaveChanges();

            return true;
        }
    }
}
