namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_PROCESS_ANP : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Process_Machines",
                c => new
                    {
                        ANP_ProcessId_FK = c.Int(nullable: false),
                        MachineId_FK = c.Int(nullable: false),
                        Name = c.String(),
                        Location = c.String(),
                        Order = c.Int(),
                        Hours = c.Decimal(precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.ANP_ProcessId_FK, t.MachineId_FK })
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Process", t => t.ANP_ProcessId_FK)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.MachineId_FK)
                .Index(t => t.ANP_ProcessId_FK)
                .Index(t => t.MachineId_FK);
            
            CreateTable(
                "dbo.Tb_ANP_ApprovalNewProducts_Process",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ANP_ApprovalNewProductsId_FK = c.Int(nullable: false),
                        TypeProcess = c.Int(),
                        FolioInstructionProcess = c.String(),
                        TypePackingId_FK = c.Int(nullable: false),
                        QuantityPacking = c.Int(),
                        ReleaseDate = c.DateTime(),
                        Observation = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        ANP_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_ANP_ApprovalNewProducts", t => t.ANP_Id)
                .ForeignKey("dbo.Tb_Cat_RQ_Packaging", t => t.TypePackingId_FK)
                .Index(t => t.TypePackingId_FK)
                .Index(t => t.ANP_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Process_Machines", "MachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Process_Machines", "ANP_ProcessId_FK", "dbo.Tb_ANP_ApprovalNewProducts_Process");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Process", "TypePackingId_FK", "dbo.Tb_Cat_RQ_Packaging");
            DropForeignKey("dbo.Tb_ANP_ApprovalNewProducts_Process", "ANP_Id", "dbo.Tb_ANP_ApprovalNewProducts");
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Process", new[] { "ANP_Id" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Process", new[] { "TypePackingId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Process_Machines", new[] { "MachineId_FK" });
            DropIndex("dbo.Tb_ANP_ApprovalNewProducts_Process_Machines", new[] { "ANP_ProcessId_FK" });
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Process");
            DropTable("dbo.Tb_ANP_ApprovalNewProducts_Process_Machines");
        }
    }
}
