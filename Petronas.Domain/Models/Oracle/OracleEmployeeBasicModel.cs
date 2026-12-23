namespace Petronas.Domain.Models
{
    public class OracleEmployeeBasicModel : OracleModel
    {
        public string Oid { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string FullName { get; set; }
        public string ADUsername { get; set; }
        public string Email { get; set; }
        public string CompanyId { get; set; }
        public string CompanyOid { get; set; }
        public string CompanyName { get; set; }
        public string OrgUnitId { get; set; }
        public string OrgUnitOid { get; set; }
        public string OrgUnitName { get; set; }
        public string SuperiorId { get; set; }
        public string SuperiorOid { get; set; }
        public string SuperiorName { get; set; }
        public string DivisionCode { get; set; }
        public string DepartmentCode { get; set; }
        public string PositionOid { get; set; }
        public string PositionName { get; set; }
        public string PhoneNo { get; set; }
    }
}
