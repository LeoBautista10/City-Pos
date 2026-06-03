namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_log_statasu_initial_optional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Sv_Folios_Log_Breathalyser", "EntryStatus", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sv_Folios_Log_Breathalyser", "EntryStatus", c => c.Int(nullable: false));
        }
    }
}
