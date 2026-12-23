namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class renametableMDEmaiSendingtoMDEmailSetting : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.MDEmailSending", newName: "MDEmailSetting");
        }

        public override void Down()
        {
            RenameTable(name: "dbo.MDEmailSetting", newName: "MDEmailSending");
        }
    }
}
