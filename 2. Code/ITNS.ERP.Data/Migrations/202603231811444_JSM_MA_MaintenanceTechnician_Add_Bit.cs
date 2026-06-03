namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_MA_MaintenanceTechnician_Add_Bit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_MA_MaintenanceLog", "EventTypeEnum", c => c.Int());
            AddColumn("dbo.Tb_MA_MaintenanceTechnician", "IsPrincipal", c => c.Boolean());
            AlterColumn("dbo.Tb_MA_Maintenance", "Description", c => c.String(nullable: false, maxLength: 1500));
            AlterColumn("dbo.Tb_MA_MaintenanceLog", "Description", c => c.String(nullable: false, maxLength: 1500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_MA_MaintenanceLog", "Description", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_MA_Maintenance", "Description", c => c.String(nullable: false, maxLength: 1000));
            DropColumn("dbo.Tb_MA_MaintenanceTechnician", "IsPrincipal");
            DropColumn("dbo.Tb_MA_MaintenanceLog", "EventTypeEnum");
        }
    }
}
