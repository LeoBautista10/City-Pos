namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_Creacionn_NuevasTablas_Engineer_Process_ProcessItem : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Engineer",
                c => new
                    {
                        RQ_RequestQuotationId_FK = c.Int(nullable: false),
                        TypeMaterial = c.Boolean(nullable: false),
                        TechnicalSpecification = c.Boolean(nullable: false),
                        Cost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.RQ_RequestQuotationId_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RQ_RequestQuotationId_FK)
                .Index(t => t.RQ_RequestQuotationId_FK);
            
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Process",
                c => new
                    {
                        RequestQuotationId_FK = c.Int(nullable: false),
                        ProcessType = c.Boolean(nullable: false),
                        ToolingType = c.Boolean(nullable: false),
                        Tolerance = c.Boolean(nullable: false),
                        CompleteDraw = c.Boolean(nullable: false),
                        RecivedSample = c.Boolean(nullable: false),
                        MeasurementEquip = c.Boolean(nullable: false),
                        Cavities = c.Int(nullable: false),
                        PiecesPerPresentation = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Observation = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.RequestQuotationId_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationId_FK)
                .Index(t => t.RequestQuotationId_FK);
            
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_ProcessItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RQ_RequestQuotationId_FK = c.Int(nullable: false),
                        Cat_MachineId_FK = c.Int(nullable: false),
                        Cat_OptionalMachineId_FK = c.Int(),
                        Hours = c.Int(),
                        Order = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.Cat_MachineId_FK)
                .ForeignKey("dbo.Tb_Cat_Machine", t => t.Cat_OptionalMachineId_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RQ_RequestQuotationId_FK)
                .Index(t => t.RQ_RequestQuotationId_FK)
                .Index(t => t.Cat_MachineId_FK)
                .Index(t => t.Cat_OptionalMachineId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_ProcessItem", "RQ_RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_ProcessItem", "Cat_OptionalMachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_ProcessItem", "Cat_MachineId_FK", "dbo.Tb_Cat_Machine");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Process", "RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Engineer", "RQ_RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_ProcessItem", new[] { "Cat_OptionalMachineId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_ProcessItem", new[] { "Cat_MachineId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_ProcessItem", new[] { "RQ_RequestQuotationId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_Process", new[] { "RequestQuotationId_FK" });
            DropIndex("dbo.Tb_RQ_RequestQuotation_Engineer", new[] { "RQ_RequestQuotationId_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_ProcessItem");
            DropTable("dbo.Tb_RQ_RequestQuotation_Process");
            DropTable("dbo.Tb_RQ_RequestQuotation_Engineer");
        }
    }
}
