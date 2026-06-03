namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_MA_MaintenanceTechnician : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_MA_MaintenanceTechnician",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MA_MaintenanceId_FK = c.Int(nullable: false),
                        TechnicianId_FK = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false,defaultValue:true),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_MA_Maintenance", t => t.MA_MaintenanceId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.TechnicianId_FK)
                .Index(t => t.MA_MaintenanceId_FK)
                .Index(t => t.TechnicianId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_MA_MaintenanceTechnician", "TechnicianId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_MA_MaintenanceTechnician", "MA_MaintenanceId_FK", "dbo.Tb_MA_Maintenance");
            DropIndex("dbo.Tb_MA_MaintenanceTechnician", new[] { "TechnicianId_FK" });
            DropIndex("dbo.Tb_MA_MaintenanceTechnician", new[] { "MA_MaintenanceId_FK" });
            DropTable("dbo.Tb_MA_MaintenanceTechnician");
        }
    }
}
