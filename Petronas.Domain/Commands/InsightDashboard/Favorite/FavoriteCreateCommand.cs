using System;

namespace Petronas.Domain.Commands.InsightDashboard.Favorite
{
    public class FavoriteCreateCommand
    {
        public Guid FavoriteId { get; set; }
        public string NameDashboard { get; set; }
    }
}
