namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddnewcolumnforMDChecklist : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDChecklist", "NewMdEnterpriseId", c => c.Guid(nullable: false));
            AddColumn("dbo.MDChecklist", "ParentEnterpriseChecklistId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.MDChecklist", "ParentEnterpriseChecklistId");
            DropColumn("dbo.MDChecklist", "NewMdEnterpriseId");
        }
    }
}
