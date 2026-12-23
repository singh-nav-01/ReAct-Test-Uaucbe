namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_filed_Aisc_MDEnterprise : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDEnterprise", "IsAisc", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.MDEnterprise", "IsAisc");
        }
    }
}
