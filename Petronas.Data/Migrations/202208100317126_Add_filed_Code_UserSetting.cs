namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_filed_Code_UserSetting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserSetting", "IsChecked", c => c.Boolean(nullable: false));
            AddColumn("dbo.UserSetting", "Code", c => c.String());
            DropColumn("dbo.UserSetting", "IsHidden");
        }

        public override void Down()
        {
            AddColumn("dbo.UserSetting", "IsHidden", c => c.Boolean(nullable: false));
            DropColumn("dbo.UserSetting", "Code");
            DropColumn("dbo.UserSetting", "IsChecked");
        }
    }
}
