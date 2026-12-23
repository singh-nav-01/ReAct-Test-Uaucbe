using Petronas.Core.Helpers;
using Petronas.Workflow.Model;
using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class PopupReportViewModel : BaseWorkflowViewModel
    {
        public Guid Id { get; set; }

        public string ReferenceNo { get; set; }

        public DateTime? Date { get; set; }


        public string Site { get; set; }


        public string Category { get; set; }


        public string Observation { get; set; }


        public PopupObserverViewModel Observer { get; set; }

        public string Action { get; set; }

        public Guid? EndorserUserId { get; set; }
    }

    public class PopupObserverViewModel
    {
        public Guid UserId { get; set; }
        public bool HasImage { get; set; }

        private string _imageUrl;
        public string ImgUrl
        {
            get
            {
                if (_imageUrl == null && HasImage && UserId != Guid.Empty)
                {
                    string serverApiUrl = CommonHelper.GetServerApiUrl();
                    _imageUrl = string.Format("{0}/api/v1/images/preview/AspNetUsers/{1}/ThumbnailPhoto", serverApiUrl, UserId);
                }

                return _imageUrl;
            }
        }

        public string Name { get; set; }

        public string Organization { get; set; }
    }
}
