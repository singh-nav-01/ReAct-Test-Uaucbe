namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateCompanyOidMaxlength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "CompanyOid", c => c.String(maxLength: 36));
            AlterColumn("dbo.UAUCReport", "CompanyOid", c => c.String(maxLength: 36));
            AlterColumn("oracle.Company", "Oid", c => c.String(maxLength: 36));
        }
        
        public override void Down()
        {
            AlterColumn("oracle.Company", "Oid", c => c.String(maxLength: 4));
            AlterColumn("dbo.UAUCReport", "CompanyOid", c => c.String(maxLength: 4));
            AlterColumn("dbo.AspNetUsers", "CompanyOid", c => c.String(maxLength: 4));
        }
    }
}
