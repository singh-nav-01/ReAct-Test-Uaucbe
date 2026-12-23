namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnReassignmentApproverIdfortableactionitem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "ReassignmentApproverId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.ActionItem", "ReassignmentApproverId");
        }
    }
}
