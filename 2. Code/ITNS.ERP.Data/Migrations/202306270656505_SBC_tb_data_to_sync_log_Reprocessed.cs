namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_data_to_sync_log_Reprocessed : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Data_to_Sync_Log", "Reprocessed", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Data_to_Sync_Log", "Reprocessed");
        }
    }
}
