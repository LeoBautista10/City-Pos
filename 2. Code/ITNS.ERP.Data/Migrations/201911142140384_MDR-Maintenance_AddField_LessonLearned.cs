namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRMaintenance_AddField_LessonLearned : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_MA_Maintenance", "LessonLearned", c => c.String(maxLength: 1000));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_MA_Maintenance", "LessonLearned");
        }
    }
}
