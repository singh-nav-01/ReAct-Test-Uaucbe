namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;

    public partial class AddMasterDataCheckList : DbMigration
    {
        public override void Up()
        {
            //RenameTable(name: "dbo.Checklist", newName: "MDChecklist");
            //AlterTableAnnotations(
            //    "dbo.MDChecklist",
            //    c => new
            //        {
            //            Id = c.Guid(nullable: false),
            //            Name = c.String(nullable: false, maxLength: 100),
            //            Description = c.String(nullable: false),
            //            IsActive = c.Boolean(nullable: false),
            //            Type = c.String(),
            //            ParentId = c.Guid(),
            //            IsDeleted = c.Boolean(nullable: false),
            //            InsertedById = c.Guid(nullable: false),
            //            InsertedAt = c.DateTime(nullable: false),
            //            UpdatedById = c.Guid(nullable: false),
            //            UpdatedAt = c.DateTime(nullable: false),
            //        },
            //    annotations: new Dictionary<string, AnnotationValues>
            //    {
            //        { 
            //            "DynamicFilter_CheckList_IsDeleted",
            //            new AnnotationValues(oldValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition", newValue: null)
            //        },
            //        { 
            //            "DynamicFilter_MDCheckList_IsDeleted",
            //            new AnnotationValues(oldValue: null, newValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition")
            //        },
            //    });

        }

        public override void Down()
        {
            AlterTableAnnotations(
                "dbo.MDChecklist",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false, maxLength: 100),
                    Description = c.String(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    Type = c.String(),
                    ParentId = c.Guid(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, AnnotationValues>
                {
                    {
                        "DynamicFilter_CheckList_IsDeleted",
                        new AnnotationValues(oldValue: null, newValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition")
                    },
                    {
                        "DynamicFilter_MDCheckList_IsDeleted",
                        new AnnotationValues(oldValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition", newValue: null)
                    },
                });

            RenameTable(name: "dbo.MDChecklist", newName: "Checklist");
        }
    }
}
