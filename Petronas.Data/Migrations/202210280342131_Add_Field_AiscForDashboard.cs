namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Field_AiscForDashboard : DbMigration
    {
        public override void Up()
        {
            AddColumn("summary.HazardExtension", "AiscObservationSource", c => c.String());
            AddColumn("summary.Hazard", "AiscObservationSource", c => c.String());
            AddColumn("summary.NearRepeatDetails", "AiscObservationSource", c => c.String());
            AddColumn("summary.NearRepeatParentChecklistDetails", "AiscObservationSource", c => c.String());
            AddColumn("summary.NearRepeat", "AiscObservationSource", c => c.String());
            AddColumn("dbo.UserSetting", "NameDashboard", c => c.String());

            Sql(@"IF ((SELECT COUNT(*) FROM UserSetting) > 0)
                BEGIN
                    UPDATE UserSetting
                    SET NameDashboard ='insights dashboard'
                END");

            Sql(@"IF ((SELECT COUNT(*) FROM AspNetUsers WHERE Email = 'PRSB.HSE@petronas.com.my') > 0)
                BEGIN
                    UPDATE AspNetUsers 
                    SET DisplayName = 'PRSB-AISC',
                    LastName = 'AISC',
                    UserName = 'PRSB-AISC',
                    Email = 'PRSB-AISC@petronas.com.my'
                    WHERE Email = 'PRSB.HSE@petronas.com.my'
                END");
        }

        public override void Down()
        {
            DropColumn("dbo.UserSetting", "NameDashboard");
            DropColumn("summary.NearRepeat", "AiscObservationSource");
            DropColumn("summary.NearRepeatParentChecklistDetails", "AiscObservationSource");
            DropColumn("summary.NearRepeatDetails", "AiscObservationSource");
            DropColumn("summary.Hazard", "AiscObservationSource");
            DropColumn("summary.HazardExtension", "AiscObservationSource");
        }
    }
}
