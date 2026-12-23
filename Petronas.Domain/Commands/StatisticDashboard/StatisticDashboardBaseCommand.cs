using Petronas.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Commands
{
    public class StatisticDashboardBaseCommand : IEnterpriseCommand
    {
        public StatisticDashboardBaseCommand()
        {
            _ChildOrgs = new List<OrganizationNodeModel>();
            _ChildLocations = new List<LocationModel>();
        }

        public string TabName { get; set; }

        public string Period { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string ReporterType { get; set; }

        public string OrganizationLevel { get; set; }
        public Guid? OrganizationId { get; set; }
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
        public Guid? LocationId { get; set; }
        public bool ShowFirstDayOfMonth { get; set; } = false;

        public RootLocationModel CurrentLocation { get; set; } // From Header
        private List<LocationModel> _ChildLocations;
        public List<LocationModel> ChildLocations
        {
            get { return _ChildLocations; }
            set { _ChildLocations = value; _LocationLeafIds = null; }
        }
        private List<Guid> _LocationLeafIds;
        public List<Guid> LocationLeafIds
        {
            get
            {
                if (_LocationLeafIds == null)
                {
                    _LocationLeafIds = new List<Guid>();
                    foreach (var childLocation in ChildLocations)
                    {
                        if (childLocation.LeafLocationIds.Any())
                            _LocationLeafIds.AddRange(childLocation.LeafLocationIds);
                        else
                            _LocationLeafIds.Add(childLocation.Id);
                    }
                }

                return _LocationLeafIds;
            }
        }

        public bool IsMisc { get; set; }
        public Guid? SponsoringDepartmentId { get; set; }
        public string CompanyOid { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public string ObservationType { get; set; }
        public string ReportStatus { get; set; }
        public string OracleCompanyName { get; set; }

        public string ReportChannel { get; set; }
    }
}
