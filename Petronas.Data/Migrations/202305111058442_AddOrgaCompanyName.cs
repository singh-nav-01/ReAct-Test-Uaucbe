namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrgaCompanyName : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "OrgaCompanyName", c => c.String(maxLength: 255));
            AlterColumn("dbo.UAUCReport", "CompanyOid", c => c.String(maxLength: 64));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.UAUCReport", "CompanyOid", c => c.String());
            DropColumn("dbo.UAUCReport", "OrgaCompanyName");
        }
    }
}
