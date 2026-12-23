namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddsomecolumnfortableActionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItem", "ActionPartyId", c => c.Guid(nullable: false));
            AddColumn("dbo.ActionItem", "ReassignedActionPartyId", c => c.Guid());
            AddColumn("dbo.ActionItem", "ActionVerifierId", c => c.Guid(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.ActionItem", "ActionVerifierId");
            DropColumn("dbo.ActionItem", "ReassignedActionPartyId");
            DropColumn("dbo.ActionItem", "ActionPartyId");
        }
    }
}
