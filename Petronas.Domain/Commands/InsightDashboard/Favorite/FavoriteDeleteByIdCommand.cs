using System;

namespace Petronas.Domain.Commands.InsightDashboard.Favorite
{
    public class FavoriteDeleteByIdCommand
    {
        public Guid FavoriteId { get; set; }
        public string NameDashboard { get; set; }
    }
}
