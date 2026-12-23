namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MergeDatabaseStaging : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.ImportTemplateUploadHistories",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            FileName = c.String(nullable: false),
            //            MimeType = c.String(nullable: false),
            //            Content = c.Binary(nullable: false),
            //            Error = c.String(),
            //            Description = c.String(),
            //            Progress = c.Int(nullable: false),
            //            Category = c.Int(nullable: false),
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
            //        { "DynamicFilter_ImportTemplateUploadHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            //DropForeignKey("dbo.ImportTemplateUploadHistories", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.ImportTemplateUploadHistories", "InsertedById", "dbo.AspNetUsers");
            //DropIndex("dbo.ImportTemplateUploadHistories", new[] { "UpdatedById" });
            //DropIndex("dbo.ImportTemplateUploadHistories", new[] { "InsertedById" });
            //DropIndex("dbo.ImportTemplateUploadHistories", new[] { "IsDeleted" });
            //DropTable("dbo.ImportTemplateUploadHistories",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_ImportTemplateUploadHistory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
        }
    }
}
