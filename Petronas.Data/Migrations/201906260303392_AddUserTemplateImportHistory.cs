namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddUserTemplateImportHistory : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.UserTemplateUploadHistories",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FileName = c.String(nullable: false),
                    MimeType = c.String(nullable: false),
                    Content = c.Binary(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UserTemplateUploadHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UserTemplateUploadHistories", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UserTemplateUploadHistories", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.UserTemplateUploadHistories", new[] { "UpdatedById" });
            DropIndex("dbo.UserTemplateUploadHistories", new[] { "InsertedById" });
            DropIndex("dbo.UserTemplateUploadHistories", new[] { "IsDeleted" });
            DropTable("dbo.UserTemplateUploadHistories",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UserTemplateUploadHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
