using Petronas.Core.Helpers;
using System;

namespace Petronas.Domain.ViewModel.Attachment
{
    public class ThumbnailAttachmentViewModel
    {
        public Guid Id { get; set; }

        public Guid? ReferenceId { get; set; }
        public string FileName { get; set; }

        public byte[] ThumbnailPhoto { get; set; }

        private string _FileType;
        public string FileType
        {
            get
            {
                if (_FileType == null)
                {
                    _FileType = FileHelper.GetMimeFromFileByte(this.ThumbnailPhoto);
                }

                return _FileType;
            }
        }

        private string _FileThumbnailName;
        public string FileThumbnailName
        {
            get
            {
                if (_FileThumbnailName == null)
                {
                    if (FileType.Contains("png"))
                    {
                        _FileThumbnailName = FileName + ".png";
                    }
                    else if (FileType.Contains("jpg") || FileType.Contains("jpeg"))
                    {
                        _FileThumbnailName = FileName + ".jpg";
                    }
                    else if (FileType.Contains("gif"))
                    {
                        _FileThumbnailName = FileName + ".gif";
                    }
                    else
                    {
                        _FileThumbnailName = FileName + ".png";
                    }
                }

                return _FileThumbnailName;
            }
        }
    }
}
