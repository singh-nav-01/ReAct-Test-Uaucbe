namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Update_UAUCInvestigation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "InvestigationRootCause", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "Question", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "Answer", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "Order", c => c.Int(nullable: false));
            DropColumn("dbo.UAUCInvestigation", "AnswerOne");
            DropColumn("dbo.UAUCInvestigation", "AnswerTwo");
            DropColumn("dbo.UAUCInvestigation", "AnswerThree");
            DropColumn("dbo.UAUCInvestigation", "AnswerFour");
            DropColumn("dbo.UAUCInvestigation", "AnswerFive");
            DropColumn("dbo.UAUCInvestigation", "InvestigationRootCause");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCInvestigation", "InvestigationRootCause", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "AnswerFive", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "AnswerFour", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "AnswerThree", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "AnswerTwo", c => c.String());
            AddColumn("dbo.UAUCInvestigation", "AnswerOne", c => c.String());
            DropColumn("dbo.UAUCInvestigation", "Order");
            DropColumn("dbo.UAUCInvestigation", "Answer");
            DropColumn("dbo.UAUCInvestigation", "Question");
            DropColumn("dbo.UAUCReport", "InvestigationRootCause");
        }
    }
}
