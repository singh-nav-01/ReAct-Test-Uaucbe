namespace Petronas.Data.Migrations.StorageDatabase
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnIsAzureBlobforAttachment : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Attachments", "IsAzureBlob", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.Attachments", "IsAzureBlob");
        }
    }
}
