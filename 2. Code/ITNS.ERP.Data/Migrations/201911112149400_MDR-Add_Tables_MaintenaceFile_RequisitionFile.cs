namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAdd_Tables_MaintenaceFile_RequisitionFile : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Req_RequisitionFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Req_RequisitionId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 60),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Req_Requisition", t => t.Req_RequisitionId_FK)
                .Index(t => t.Req_RequisitionId_FK);
            
            CreateTable(
                "dbo.Tb_MA_MaintenanceFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MA_MaintenanceId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 60),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_MA_Maintenance", t => t.MA_MaintenanceId_FK)
                .Index(t => t.MA_MaintenanceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_MA_MaintenanceFile", "MA_MaintenanceId_FK", "dbo.Tb_MA_Maintenance");
            DropForeignKey("dbo.Tb_Req_RequisitionFile", "Req_RequisitionId_FK", "dbo.Tb_Req_Requisition");
            DropIndex("dbo.Tb_MA_MaintenanceFile", new[] { "MA_MaintenanceId_FK" });
            DropIndex("dbo.Tb_Req_RequisitionFile", new[] { "Req_RequisitionId_FK" });
            DropTable("dbo.Tb_MA_MaintenanceFile");
            DropTable("dbo.Tb_Req_RequisitionFile");
        }
    }
}
