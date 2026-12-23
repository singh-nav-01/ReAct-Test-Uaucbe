namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeActionCustomScriptFunctionforCommandApproveDueDateExtensionWFL : DbMigration
    {
        public override void Up()
        {
            Sql(@"Update[dbo].[WorkflowStateCommand]
                  SET ActionCustomScriptFunction = 'onApproveRevisedDueDate'
                  WHERE InternalName = 'ApproveDueDateExtension'");
        }

        public override void Down()
        {
        }
    }
}
