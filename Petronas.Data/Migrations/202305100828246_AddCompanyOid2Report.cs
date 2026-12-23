namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCompanyOid2Report : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "CompanyOid", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "CompanyOid");
        }
    }
}
