using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class ImagesService : BaseService, IImagesService
    {
        public ImagesService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<ImagesPreviewViewModel> GetPreviewStreamAsync(GetImagesPreviewCommand request)
        {
            return commandProcessor.ProcessAsync<GetImagesPreviewCommand, ImagesPreviewViewModel>(request);
        }
    }
}
