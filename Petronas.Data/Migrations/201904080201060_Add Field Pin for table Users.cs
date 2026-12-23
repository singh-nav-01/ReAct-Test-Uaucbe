namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddFieldPinfortableUsers : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Pin", c => c.Int(nullable: false));
            DropColumn("dbo.Attachments", "ReferenceType");
        }

        public override void Down()
        {
            AddColumn("dbo.Attachments", "ReferenceType", c => c.String());
            DropColumn("dbo.AspNetUsers", "Pin");
        }
    }
}
