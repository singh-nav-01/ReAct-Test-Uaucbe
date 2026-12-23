using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Common
{
    public class TreeNodeViewModel
    {
        public Guid MDEnterpriseId { get; set; }
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public string EnterpriseTypeName { get; set; }
        public List<TreeNodeViewModel> Children { get; set; }
        public bool IsRequirePerformanceReport { get; set; }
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
        public bool IsDisabled { get; set; }
        public string ColorCode { get; set; }

        // Quality Checking Criteria
        public bool IsLocation { get; set; }
        public bool IsPeople { get; set; }
        public bool IsActivity { get; set; }
        public bool IsEntity { get; set; }

        private List<string> _listQualityCheckingCriteria;
        public List<string> ListQualityCheckingCriteria
        {
            get
            {
                if (_listQualityCheckingCriteria == null)
                {
                    _listQualityCheckingCriteria = new List<string>();
                    if (IsLocation) _listQualityCheckingCriteria.Add("Location");
                    if (IsPeople) _listQualityCheckingCriteria.Add("People");
                    if (IsActivity) _listQualityCheckingCriteria.Add("Activity");
                    if (IsEntity) _listQualityCheckingCriteria.Add("Entity");
                }

                return _listQualityCheckingCriteria;
            }
        } // [Location, People, Activity, Entity]

        public bool IsDisableEnterprise { get; set; } = true;
        public string EnterpriseByTypeMenu { get; set; }

    }
    public class TreeNodeLevel
    {
        public Guid Id { get; set; }
        public string EnterpriseType { get; set; }
        public int HierarchyLevel { get; set; }
    }
}
