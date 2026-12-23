namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;

    public partial class UpdateMDEnterpriseMappingTable : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.MDCheckListInterpriseMapping", newName: "MDCheckListEnterpriseMapping");
            AlterTableAnnotations(
                "dbo.MDCheckListEnterpriseMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Action = c.String(),
                    MDEnterpriseId = c.Guid(),
                    CheckListId = c.Guid(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, AnnotationValues>
                {
                    {
                        "DynamicFilter_MDCheckListEnterpriseMapping_IsDeleted",
                        new AnnotationValues(oldValue: null, newValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition")
                    },
                    {
                        "DynamicFilter_MDCheckListInterpriseMapping_IsDeleted",
                        new AnnotationValues(oldValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition", newValue: null)
                    },
                });

            AlterColumn("dbo.MDCheckListEnterpriseMapping", "Name", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.MDCheckListEnterpriseMapping", "Name", c => c.String(nullable: false, maxLength: 100));
            AlterTableAnnotations(
                "dbo.MDCheckListEnterpriseMapping",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Action = c.String(),
                    MDEnterpriseId = c.Guid(),
                    CheckListId = c.Guid(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, AnnotationValues>
                {
                    {
                        "DynamicFilter_MDCheckListEnterpriseMapping_IsDeleted",
                        new AnnotationValues(oldValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition", newValue: null)
                    },
                    {
                        "DynamicFilter_MDCheckListInterpriseMapping_IsDeleted",
                        new AnnotationValues(oldValue: null, newValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition")
                    },
                });

            RenameTable(name: "dbo.MDCheckListEnterpriseMapping", newName: "MDCheckListInterpriseMapping");
        }
    }
}
