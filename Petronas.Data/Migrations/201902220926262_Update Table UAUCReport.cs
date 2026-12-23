namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateTableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "CompanyId", c => c.Guid());
            AddColumn("dbo.UAUCReport", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("dbo.UAUCReport", "IsExternalReporter", c => c.Boolean(nullable: false));
            AlterColumn("dbo.UAUCReport", "WorkflowInstanceId", c => c.Guid());
        }

        public override void Down()
        {
            AlterColumn("dbo.UAUCReport", "WorkflowInstanceId", c => c.Guid(nullable: false));
            DropColumn("dbo.UAUCReport", "IsExternalReporter");
            DropColumn("dbo.UAUCReport", "SponsoringDepartmentId");
            DropColumn("dbo.UAUCReport", "CompanyId");
        }
    }
}
