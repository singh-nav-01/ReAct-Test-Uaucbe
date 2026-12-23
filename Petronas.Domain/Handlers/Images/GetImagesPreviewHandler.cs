using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.HistoryTracking
{
    public class GetImagesPreviewHandler : BaseHandler, ICommandHandler<GetImagesPreviewCommand, ImagesPreviewViewModel>
    {
        public GetImagesPreviewHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<ImagesPreviewViewModel> ExecuteAsync(GetImagesPreviewCommand request)
        {
            string queryData = "SELECT " + request.FieldName + " FROM " + request.TableName + " WHERE Id = '" + request.Id + "'";
            byte[] fileByte = unitOfWork.DataContext.Database.SqlQuery<byte[]>(queryData).FirstOrDefault();
            string mimeType = FileHelper.GetMimeFromFileByte(fileByte);
            if (!string.IsNullOrEmpty(mimeType) && mimeType.Contains("image"))
            {
                return new ImagesPreviewViewModel()
                {
                    MimeType = mimeType,
                    Stream = new MemoryStream(fileByte),
                };
            }

            return null;
        }
    }
}