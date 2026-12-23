using Petronas.Core.Command;
using Petronas.Core.Model;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public interface IEnterpriseCommand : ICommand
    {
        string TabName { get; set; }
        string ReporterType { get; set; }

        Guid? BuId { get; set; }

        Guid? SubBuId { get; set; }
        List<OrganizationNodeModel> ChildOrgs { get; set; }
        List<Guid> OpuLeafIds { get; }

        Guid? OpuId { get; set; }
        Guid? LocationId { get; set; }

        RootLocationModel CurrentLocation { get; set; }
        List<LocationModel> ChildLocations { get; set; }
        List<Guid> LocationLeafIds { get; }

        bool IsMisc { get; set; }
    }
}
