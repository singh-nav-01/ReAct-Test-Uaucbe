namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class uaucReport_Add_Deaprtment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "ActionPartyDepartmentId", c => c.Guid());
            AddColumn("dbo.ActionItem", "ActionVerifierDepartmentId", c => c.Guid());
            AddColumn("dbo.UAUCReport", "EndorserResumptionDepartmentId", c => c.Guid());
            AddColumn("dbo.UAUCReportOtherObserver", "DepartmentId", c => c.Guid());
            AddColumn("dbo.UAUCReportOtherEndorser", "DepartmentId", c => c.Guid());
        }
        
        public override void Down()
        {
            DropColumn("dbo.UAUCReportOtherEndorser", "DepartmentId");
            DropColumn("dbo.UAUCReportOtherObserver", "DepartmentId");
            DropColumn("dbo.UAUCReport", "EndorserResumptionDepartmentId");
            DropColumn("dbo.ActionItem", "ActionVerifierDepartmentId");
            DropColumn("dbo.ActionItem", "ActionPartyDepartmentId");
        }
    }
}
