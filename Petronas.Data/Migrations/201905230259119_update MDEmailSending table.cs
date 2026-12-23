namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class updateMDEmailSendingtable : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.MDEmailSending", "MDEnterpriseId");
            AddForeignKey("dbo.MDEmailSending", "MDEnterpriseId", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.MDEmailSending", "MDEnterpriseId", "dbo.MDEnterprise");
            DropIndex("dbo.MDEmailSending", new[] { "MDEnterpriseId" });
        }
    }
}
