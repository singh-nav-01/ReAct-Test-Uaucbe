namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdatecolumnActionItem : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ActionItem", "ActionPartyId", c => c.Guid());
            AlterColumn("dbo.ActionItem", "ActionVerifierId", c => c.Guid());
        }

        public override void Down()
        {
            AlterColumn("dbo.ActionItem", "ActionVerifierId", c => c.Guid(nullable: false));
            AlterColumn("dbo.ActionItem", "ActionPartyId", c => c.Guid(nullable: false));
        }
    }
}
