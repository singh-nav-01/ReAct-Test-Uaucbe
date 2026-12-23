namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddAnalyticTooltip : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AnalyticTooltip",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Code = c.String(),
                    Title = c.String(),
                    Description = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_AnalyticTooltip_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);
            SqlFile(path + @"\Migrations\Scripts\20200804_Init_Data_Analytic_Tooltip.sql");
        }

        public override void Down()
        {
            DropForeignKey("dbo.AnalyticTooltip", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.AnalyticTooltip", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.AnalyticTooltip", new[] { "UpdatedById" });
            DropIndex("dbo.AnalyticTooltip", new[] { "InsertedById" });
            DropIndex("dbo.AnalyticTooltip", new[] { "IsDeleted" });
            DropTable("dbo.AnalyticTooltip",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_AnalyticTooltip_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
