using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class MdCompanyViewModel : MasterDataBaseViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Oid { get; set; }
        public string LastUpdateAt
        {
            get
            {
                return UpdatedAt.HasValue ? UpdatedAt.Value.ToString("dd MMM yyyy h:mm tt") : null;
            }
        }
    }
}
