namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_MA_MaintenanceLog_AddhoursOprtional : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_MA_MaintenanceLog", "Hours", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_MA_MaintenanceLog", "Hours");
        }
    }
}
