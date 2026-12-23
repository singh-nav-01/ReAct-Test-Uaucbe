namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Petronas8 : DbMigration
    {
        public override void Up()
        {

        }

        public override void Down()
        {
            DropColumn("dbo.MDChecklist", "ParentEnterpriseChecklistId");
            DropColumn("dbo.MDChecklist", "NewMdEnterpriseId");
        }
    }
}
