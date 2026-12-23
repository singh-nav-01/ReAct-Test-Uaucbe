namespace Petronas.Data.Migrations.StorageDatabase
{
    using System.Data.Entity.Migrations;

    public partial class InitialMigration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Attachments",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FileName = c.String(),
                    Extension = c.String(),
                    Mime = c.String(),
                    ContentFile = c.Binary(),
                    DocumentName = c.String(),
                    Meta = c.String(),
                    AttachmentType = c.String(),
                    DocumentType = c.String(),
                    DocumentUrl = c.String(),
                    ReferenceId = c.Guid(),
                    IsDeleTable = c.Boolean(nullable: false),
                    ReferenceType = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .Index(t => t.IsDeleted);

        }

        public override void Down()
        {
            DropIndex("dbo.Attachments", new[] { "IsDeleted" });
            DropTable("dbo.Attachments");
        }
    }
}
