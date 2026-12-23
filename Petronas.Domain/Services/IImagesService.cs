using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IImagesService
    {
        Task<ImagesPreviewViewModel> GetPreviewStreamAsync(GetImagesPreviewCommand request);
    }
}
