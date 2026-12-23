namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class uaucreport_add_Department_v1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReportOtherResumptionAuthority", "DepartmentId", c => c.Guid());
        }
        
        public override void Down()
        {
            DropColumn("dbo.UAUCReportOtherResumptionAuthority", "DepartmentId");
        }
    }
}
