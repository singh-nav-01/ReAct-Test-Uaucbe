using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class BaseDataTableViewModel
    {
        public BaseDataTableViewModel()
        {
            //Categories = new List<string>();
        }

        [DataMember(Name = "id")]
        public Guid? Id { get; set; }

        [DataMember(Name = "referenceNo")]
        //[ExcelHeader("ID", 1)]
        public string ReferenceNo { get; set; }

        [DataMember(Name = "date")]
        //[ExcelHeader("Date", 2)]
        public DateTime? Date { get; set; }

        [DataMember(Name = "site")]
        //[ExcelHeader("Site", 3)]
        public string Site { get; set; }

        [DataMember(Name = "category")]
        //[ExcelHeader("Category", 4)]
        public string Category
        {
            get
            {
                if (!string.IsNullOrEmpty(ParentChecklistNames))
                {
                    var lstParentChecklistName = ParentChecklistNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
                    return string.Join(", ", lstParentChecklistName);
                }

                return null;
            }
        }

        public string ParentChecklistNames { get; set; }

        [DataMember(Name = "observation")]
        //[ExcelHeader("Observation", 5)]
        public string Observation { get; set; }

        [DataMember(Name = "observer")]
        public ObserverViewModel Observer
        {
            get
            {
                if (this.TypeOfSubmission == Constant.UAUC.SubmitReportType.SubmitOwnReport)
                    return ObserverInsertedBy;

                if (this.ObserverReporterId != null)
                    return this.ObserverReporterId;

                return ObserverReporter;
            }
        }

        public string TypeOfSubmission { get; set; }
        public ObserverViewModel ObserverInsertedBy { get; set; }
        public ObserverViewModel ObserverReporterId { get; set; }
        public ObserverViewModel ObserverReporter { get; set; }

        //[ExcelHeader("Observer", 9)]
        public string ObserverInfor
        {
            get
            {
                return Observer != null ? $"{Observer.Name}\r\n{Observer.Organization}" : string.Empty;
            }
        }

        [DataMember(Name = "action")]
        //[ExcelHeader("Correct/Immediate Action", 10)]
        public string Action { get; set; }
    }

    [DataContract]
    public class ObserverViewModel
    {
        [DataMember(Name = "userId")]
        public Guid UserId { get; set; }
        public bool HasImage { get; set; }

        private string _imageUrl;
        [DataMember(Name = "imgUrl")]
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

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "organization")]
        public string Organization { get; set; }
    }
}
