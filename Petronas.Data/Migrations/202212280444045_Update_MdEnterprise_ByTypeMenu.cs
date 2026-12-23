namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Update_MdEnterprise_ByTypeMenu : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDEnterprise", "EnterpriseByTypeMenu", c => c.String());
            DropColumn("dbo.MDEnterprise", "IsAisc");
        }

        public override void Down()
        {
            AddColumn("dbo.MDEnterprise", "IsAisc", c => c.Boolean(nullable: false));
            DropColumn("dbo.MDEnterprise", "EnterpriseByTypeMenu");
        }
    }
}
