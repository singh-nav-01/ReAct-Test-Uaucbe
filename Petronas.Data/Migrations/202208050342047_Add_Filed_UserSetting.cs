namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Filed_UserSetting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserSetting", "Order", c => c.Int());
            AddColumn("dbo.UserSetting", "IsHidden", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UserSetting", "IsHidden");
            DropColumn("dbo.UserSetting", "Order");
        }
    }
}
