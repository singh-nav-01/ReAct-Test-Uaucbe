using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class DashboardTreeNodeViewModel
    {
        public DashboardTreeNodeViewModel()
        {
            Children = new List<DashboardTreeNodeViewModel>();
        }

        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "order")]
        public int Order { get; set; }

        [DataMember(Name = "typeName")]
        public string TypeName { get; set; }

        [DataMember(Name = "colorCode")]
        public string ColorCode { get; set; }

        [DataMember(Name = "parentId")]
        public Guid? ParentId { get; set; }

        [DataMember(Name = "opuId")]
        public Guid? OpuId { get; set; } // for Location

        [DataMember(Name = "opuPdtId")]
        public Guid? OpuPdtId { get; set; } // for Location

        [DataMember(Name = "locationId")]
        public Guid? LocationId { get; set; } // for OpuId

        //[DataMember(Name = "fullTextSearch")]
        //public string FullTextSearch
        //{
        //    get
        //    {
        //        if (Children != null && Children.Any())
        //        {
        //            var lstNameNested = Children.Select(d => d.FullTextSearch).ToList();
        //            if (!string.IsNullOrEmpty(Name))
        //            {
        //                lstNameNested.Insert(0, Name);
        //            }
        //            return string.Join("#_#", lstNameNested);
        //        }

        //        return Name;
        //    }
        //}

        [DataMember(Name = "children")]
        public List<DashboardTreeNodeViewModel> Children { get; set; }

        // Quality Checking Criteria
        [DataMember(Name = "isLocation")] // for clone
        public bool IsLocation { get; set; }

        [DataMember(Name = "isPeople")] // for clone
        public bool IsPeople { get; set; }

        [DataMember(Name = "isActivity")] // for clone
        public bool IsActivity { get; set; }

        [DataMember(Name = "isEntity")] // for clone
        public bool IsEntity { get; set; }

        [DataMember(Name = "isFavorite")]
        public bool IsFavorite { get; set; }

        [DataMember(Name = "locationLevel")]
        public int? LocationLevel { get; set; }

        private List<string> _listQualityCheckingCriteria;
        [DataMember(Name = "listQualityCheckingCriteria")]
        public List<string> ListQualityCheckingCriteria
        {
            get
            {
                if (_listQualityCheckingCriteria == null)
                {
                    if (IsLocation || IsPeople || IsActivity || IsEntity)
                    {
                        _listQualityCheckingCriteria = new List<string>();
                        if (IsLocation) _listQualityCheckingCriteria.Add("Location");
                        if (IsPeople) _listQualityCheckingCriteria.Add("People");
                        if (IsActivity) _listQualityCheckingCriteria.Add("Activity");
                        if (IsEntity) _listQualityCheckingCriteria.Add("Entity");
                    }
                }

                return _listQualityCheckingCriteria;
            }
        } // [Location, People, Activity, Entity]

        public override string ToString()
        {
            return this.Name + "-" + this.TypeName;
        }
    }
}
