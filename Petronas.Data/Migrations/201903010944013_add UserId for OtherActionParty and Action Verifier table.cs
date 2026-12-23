namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class addUserIdforOtherActionPartyandActionVerifiertable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItemOtherActionParty", "UserId", c => c.Guid(nullable: false));
            AddColumn("dbo.ActionVerifiers", "UserId", c => c.Guid());
            AlterColumn("dbo.ActionItemOtherActionParty", "UserName", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.ActionItemOtherActionParty", "UserName", c => c.String(nullable: false));
            DropColumn("dbo.ActionVerifiers", "UserId");
            DropColumn("dbo.ActionItemOtherActionParty", "UserId");
        }
    }
}
