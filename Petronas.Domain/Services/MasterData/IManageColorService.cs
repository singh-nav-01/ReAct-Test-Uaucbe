using Petronas.Domain.Commands;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IManageColorService
    {
        Task<bool> UpdateColorAsync(UpdateColorCommand request);
    }
}
