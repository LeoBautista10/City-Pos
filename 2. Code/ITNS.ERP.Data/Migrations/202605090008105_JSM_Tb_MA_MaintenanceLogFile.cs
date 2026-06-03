namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_MA_MaintenanceLogFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_MA_MaintenanceLogFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tb_MA_MaintenanceLogId_Fk = c.Int(nullable: false),
                        Tb_MA_MaintenanceFileId_Fk = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_MA_MaintenanceFile", t => t.Tb_MA_MaintenanceFileId_Fk)
                .ForeignKey("dbo.Tb_MA_MaintenanceLog", t => t.Tb_MA_MaintenanceLogId_Fk)
                .Index(t => t.Tb_MA_MaintenanceLogId_Fk)
                .Index(t => t.Tb_MA_MaintenanceFileId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_MA_MaintenanceLogFile", "Tb_MA_MaintenanceLogId_Fk", "dbo.Tb_MA_MaintenanceLog");
            DropForeignKey("dbo.Tb_MA_MaintenanceLogFile", "Tb_MA_MaintenanceFileId_Fk", "dbo.Tb_MA_MaintenanceFile");
            DropIndex("dbo.Tb_MA_MaintenanceLogFile", new[] { "Tb_MA_MaintenanceFileId_Fk" });
            DropIndex("dbo.Tb_MA_MaintenanceLogFile", new[] { "Tb_MA_MaintenanceLogId_Fk" });
            DropTable("dbo.Tb_MA_MaintenanceLogFile");
        }
    }
}
