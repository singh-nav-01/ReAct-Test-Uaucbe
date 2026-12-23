namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddMergeMigration : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.UserTemplateUploadHistories",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            FileName = c.String(nullable: false),
            //            MimeType = c.String(nullable: false),
            //            Content = c.Binary(nullable: false),
            //            Description = c.String(),
            //            Progress = c.Int(nullable: false),
            //            TotalRecords = c.Int(nullable: false),
            //            IsActive = c.Boolean(nullable: false),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UserTemplateUploadHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //AlterColumn("dbo.AspNetUsers", "Pin", c => c.String());
        }

        public override void Down()
        {
            //DropForeignKey("dbo.UserTemplateUploadHistories", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UserTemplateUploadHistories", "InsertedById", "dbo.AspNetUsers");
            //DropIndex("dbo.UserTemplateUploadHistories", new[] { "UpdatedById" });
            //DropIndex("dbo.UserTemplateUploadHistories", new[] { "InsertedById" });
            //DropIndex("dbo.UserTemplateUploadHistories", new[] { "IsDeleted" });
            //AlterColumn("dbo.AspNetUsers", "Pin", c => c.String(maxLength: 10));
            //DropTable("dbo.UserTemplateUploadHistories",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UserTemplateUploadHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
        }
    }
}
