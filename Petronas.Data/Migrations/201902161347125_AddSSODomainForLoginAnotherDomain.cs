namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSSODomainForLoginAnotherDomain : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.CredentialSource", "SsoDomain", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.CredentialSource", "SsoDomain");
        }
    }
}
