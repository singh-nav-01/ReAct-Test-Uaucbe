namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddedreferencetypeintoAttachment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Attachments", "ReferenceType", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Attachments", "ReferenceType");
        }
    }
}
