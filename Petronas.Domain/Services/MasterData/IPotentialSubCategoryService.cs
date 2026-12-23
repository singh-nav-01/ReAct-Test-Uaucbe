using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IPotentialSubCategoryService
    {
        Task<List<PotentialSubCategoryViewModel>> GetAllAsync(GetAllPotentialSubCategoryCommand request);
        Task<bool> SyncAsync(SyncPotentialSubCategoryCommand request);
        Task<bool> UpdateAsync(UpdatePotentialSubCategoryCommand request);
    }
}