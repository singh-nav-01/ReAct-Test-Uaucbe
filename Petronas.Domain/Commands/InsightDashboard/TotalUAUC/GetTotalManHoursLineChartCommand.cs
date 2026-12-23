using Petronas.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Commands
{
    public class GetTotalManHoursLineChartCommand
    {
        public GetTotalManHoursLineChartCommand()
        {
            _ChildOrgs = new List<OrganizationNodeModel>();
        }

        public int Year { get; set; } = DateTime.Now.Year;
        public Guid? BuId { get; set; }

        public Guid? SubBuId { get; set; }
        private List<OrganizationNodeModel> _ChildOrgs;
        public List<OrganizationNodeModel> ChildOrgs
        {
            get { return _ChildOrgs; }
            set { _ChildOrgs = value; _OpuLeafIds = null; }
        }
        private List<Guid> _OpuLeafIds;
        public List<Guid> OpuLeafIds
        {
            get
            {
                if (_OpuLeafIds == null)
                {
                    _OpuLeafIds = new List<Guid>();
                    foreach (var Child in ChildOrgs)
                    {
                        if (Child.LeafOpuIds.Any())
                            _OpuLeafIds.AddRange(Child.LeafOpuIds);
                        else
                            _OpuLeafIds.Add(Child.Id);
                    }
                }

                return _OpuLeafIds;
            }
        }

        public Guid? OpuId { get; set; }
        public string HazardClassification { get; set; }
    }
}
