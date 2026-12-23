namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MergeConflictDb : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.WorkflowHistory", "IsMarkedAsDelete", c => c.Boolean());
            //AddColumn("dbo.WorkflowHistory", "IsMarkedAsRead", c => c.Boolean());
            //DropColumn("dbo.UAUCReport", "IsMarkedAsDelete");
            //DropColumn("dbo.UAUCReport", "IsMarkedAsRead");
        }

        public override void Down()
        {
            //AddColumn("dbo.UAUCReport", "IsMarkedAsRead", c => c.Boolean());
            //AddColumn("dbo.UAUCReport", "IsMarkedAsDelete", c => c.Boolean());
            //DropColumn("dbo.WorkflowHistory", "IsMarkedAsRead");
            //DropColumn("dbo.WorkflowHistory", "IsMarkedAsDelete");
        }
    }
}
