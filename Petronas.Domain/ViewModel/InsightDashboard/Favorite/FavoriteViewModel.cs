using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.InsightDashboard.Favorite
{
    [DataContract]
    public class FavoriteViewModel
    {
        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [DataMember(Name = "favoriteId")]
        public Guid FavoriteId { get; set; }

        [DataMember(Name = "favoriteName")]
        public string FavoriteName { get; set; }
    }
}
