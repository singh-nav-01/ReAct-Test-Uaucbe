using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class AnalyticTooltipViewModel : BaseViewModelWithoutDataContract
    {
        public AnalyticTooltipViewModel()
        {
            Children = new List<AnalyticTooltipChildModel>();
        }

        public string Code { get; set; }
        public string TitleInternal { get; set; }
        public string Title
        {
            get
            {
                return $"{Code}. {TitleInternal}";
            }
        }
        public string Description { get; set; }
        public IEnumerable<AnalyticTooltipChildModel> Children { get; set; }
    }

    public class AnalyticTooltipChildModel : BaseViewModelWithoutDataContract
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string TitleInternal { get; set; }
        public string Title
        {
            get
            {
                return $"{Code}. {TitleInternal}";
            }
        }
        public string Description { get; set; }
    }
}
