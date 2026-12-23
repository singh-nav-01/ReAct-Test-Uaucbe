using Petronas.Core.Helpers;
using System;

namespace Petronas.Domain.ViewModel.User
{
    public class UserPhotoViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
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

        private string _FileUserName;
        public string FileUserName
        {
            get
            {
                if (_FileUserName == null)
                {
                    if (FileType.Contains("png"))
                    {
                        _FileUserName = UserName + ".png";
                    }
                    else if (FileType.Contains("jpg") || FileType.Contains("jpeg"))
                    {
                        _FileUserName = UserName + ".jpg";
                    }
                    else if (FileType.Contains("gif"))
                    {
                        _FileUserName = UserName + ".gif";
                    }
                    else
                    {
                        _FileUserName = UserName + ".png";
                    }
                }

                return _FileUserName;
            }
        }
    }
}
