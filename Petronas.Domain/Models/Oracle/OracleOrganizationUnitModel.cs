namespace Petronas.Domain.Models
{
    public class OracleOrganizationUnitModel : OracleModel
    {
        public string Oid { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Attributes { get; set; }
    }
}
