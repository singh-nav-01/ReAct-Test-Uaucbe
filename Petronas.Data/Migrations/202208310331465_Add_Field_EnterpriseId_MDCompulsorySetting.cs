namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Field_EnterpriseId_MDCompulsorySetting : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDCompulsorySetting", "EnterpriseId", c => c.Guid());
            CreateIndex("dbo.MDCompulsorySetting", "EnterpriseId");
            AddForeignKey("dbo.MDCompulsorySetting", "EnterpriseId", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDCompulsorySetting", "EnterpriseId", "dbo.MDEnterprise");
            DropIndex("dbo.MDCompulsorySetting", new[] { "EnterpriseId" });
            DropColumn("dbo.MDCompulsorySetting", "EnterpriseId");
        }
    }
}
