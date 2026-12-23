namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MergeMigrate : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.UAUCReportActivities",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            UAUCReportId = c.Guid(nullable: false),
            //            ActivityId = c.Guid(nullable: false),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCReportActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.UAUCReportId)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateTable(
            //    "dbo.MDActivity",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            Name = c.String(nullable: false),
            //            Description = c.String(nullable: false),
            //            IsActive = c.Boolean(nullable: false),
            //            TypeLevel = c.String(),
            //            MDEnterpriseId = c.Guid(nullable: false),
            //            ParentEnterpriseActivityId = c.Guid(),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_MDActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateTable(
            //    "dbo.UAUCReportOtherObserver",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            UAUCReportId = c.Guid(nullable: false),
            //            UserName = c.String(),
            //            DisplayName = c.String(),
            //            UserId = c.Guid(),
            //            IsRegisterUser = c.Boolean(nullable: false),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCReportOtherObserver_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.UAUCReportId)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //CreateTable(
            //    "dbo.UAUCReportOtherResumptionAuthority",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            UAUCReportId = c.Guid(nullable: false),
            //            UserName = c.String(),
            //            UserId = c.Guid(nullable: false),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCReportOtherResumptionAuthority_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    })
            //    .PrimaryKey(t => t.Id)
            //    .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
            //    .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
            //    .Index(t => t.UAUCReportId)
            //    .Index(t => t.IsDeleted)
            //    .Index(t => t.InsertedById)
            //    .Index(t => t.UpdatedById);

            //AddColumn("dbo.AspNetUsers", "DepartmentId", c => c.Guid());
            //AddColumn("dbo.AspNetUsers", "LastLoginEnterpriseId", c => c.Guid());
            //AddColumn("dbo.MDLocation", "IsProcessArea", c => c.Boolean());
            //AddColumn("dbo.UAUCReport", "ResumptionAuthorityId", c => c.Guid());
            //AddColumn("dbo.UAUCReport", "PtwRelated", c => c.Boolean());
            //AddColumn("dbo.UAUCReport", "PtwNumber", c => c.String());
            //AddColumn("dbo.UAUCReport", "ResumptionAuthorityDate", c => c.DateTime());
            //AddColumn("dbo.UAUCReport", "Remark", c => c.String(maxLength: 256));
            //AddColumn("dbo.UAUCReport", "Company", c => c.String());
            //AddColumn("dbo.UAUCReport", "IsProcessArea", c => c.Boolean());
        }

        public override void Down()
        {
            //DropForeignKey("dbo.UAUCReportOtherResumptionAuthority", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCReportOtherResumptionAuthority", "UAUCReportId", "dbo.UAUCReport");
            //DropForeignKey("dbo.UAUCReportOtherResumptionAuthority", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCReportOtherObserver", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCReportOtherObserver", "UAUCReportId", "dbo.UAUCReport");
            //DropForeignKey("dbo.UAUCReportOtherObserver", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.MDActivity", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.MDActivity", "InsertedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCReportActivities", "UpdatedById", "dbo.AspNetUsers");
            //DropForeignKey("dbo.UAUCReportActivities", "UAUCReportId", "dbo.UAUCReport");
            //DropForeignKey("dbo.UAUCReportActivities", "InsertedById", "dbo.AspNetUsers");
            //DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCReportOtherResumptionAuthority", new[] { "UAUCReportId" });
            //DropIndex("dbo.UAUCReportOtherObserver", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCReportOtherObserver", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCReportOtherObserver", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCReportOtherObserver", new[] { "UAUCReportId" });
            //DropIndex("dbo.MDActivity", new[] { "UpdatedById" });
            //DropIndex("dbo.MDActivity", new[] { "InsertedById" });
            //DropIndex("dbo.MDActivity", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCReportActivities", new[] { "UpdatedById" });
            //DropIndex("dbo.UAUCReportActivities", new[] { "InsertedById" });
            //DropIndex("dbo.UAUCReportActivities", new[] { "IsDeleted" });
            //DropIndex("dbo.UAUCReportActivities", new[] { "UAUCReportId" });
            //DropColumn("dbo.UAUCReport", "IsProcessArea");
            //DropColumn("dbo.UAUCReport", "Company");
            //DropColumn("dbo.UAUCReport", "Remark");
            //DropColumn("dbo.UAUCReport", "ResumptionAuthorityDate");
            //DropColumn("dbo.UAUCReport", "PtwNumber");
            //DropColumn("dbo.UAUCReport", "PtwRelated");
            //DropColumn("dbo.UAUCReport", "ResumptionAuthorityId");
            //DropColumn("dbo.MDLocation", "IsProcessArea");
            //DropColumn("dbo.AspNetUsers", "LastLoginEnterpriseId");
            //DropColumn("dbo.AspNetUsers", "DepartmentId");
            //DropTable("dbo.UAUCReportOtherResumptionAuthority",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCReportOtherResumptionAuthority_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
            //DropTable("dbo.UAUCReportOtherObserver",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCReportOtherObserver_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
            //DropTable("dbo.MDActivity",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_MDActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
            //DropTable("dbo.UAUCReportActivities",
            //    removedAnnotations: new Dictionary<string, object>
            //    {
            //        { "DynamicFilter_UAUCReportActivity_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
            //    });
        }
    }
}
