namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnReferenceNumberfortableWorkflowHistory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.WorkflowHistory", "ReferenceNumber", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.WorkflowHistory", "ReferenceNumber");
        }
    }
}
