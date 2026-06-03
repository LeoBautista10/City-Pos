namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CartaprteGoods_tbs : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CFDI_InvoiceTransferInformation_GoodsId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 4),
                        IDOrigen = c.String(nullable: false, maxLength: 10),
                        IDDestino = c.String(nullable: false, maxLength: 10),
                        CvesTransporteId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", t => t.CFDI_InvoiceTransferInformation_GoodsId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_CveTransporte", t => t.CvesTransporteId_FK)
                .Index(t => t.CFDI_InvoiceTransferInformation_GoodsId_FK)
                .Index(t => t.CvesTransporteId_FK);
            
            CreateTable(
                "dbo.Tb_CFDI_InvoiceTransferInformation_GoodsdentificationGuides",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CFDI_InvoiceTransferInformation_GoodsId_FK = c.Int(nullable: false),
                        Number = c.String(nullable: false, maxLength: 30),
                        Description = c.String(nullable: false, maxLength: 1000),
                        Weight = c.Decimal(nullable: false, precision: 18, scale: 3),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", t => t.CFDI_InvoiceTransferInformation_GoodsId_FK)
                .Index(t => t.CFDI_InvoiceTransferInformation_GoodsId_FK);
            
            CreateTable(
                "dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CFDI_InvoiceTransferInformation_GoodsId_FK = c.Int(nullable: false),
                        Pedimento = c.String(nullable: false, maxLength: 21),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", t => t.CFDI_InvoiceTransferInformation_GoodsId_FK)
                .Index(t => t.CFDI_InvoiceTransferInformation_GoodsId_FK);
            
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "PesoBruto", c => c.Decimal(precision: 18, scale: 4));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "PesoNeto", c => c.Decimal(precision: 18, scale: 4));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "PesoTara", c => c.Decimal(precision: 18, scale: 4));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "NumPiezas", c => c.Int());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", "CvesTransporteId_FK", "dbo.Tb_Sys_SAT_CPorte_CveTransporte");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", "CFDI_InvoiceTransferInformation_GoodsId_FK", "dbo.Tb_CFDI_InvoiceTransferInformation_Goods");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", "CFDI_InvoiceTransferInformation_GoodsId_FK", "dbo.Tb_CFDI_InvoiceTransferInformation_Goods");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsdentificationGuides", "CFDI_InvoiceTransferInformation_GoodsId_FK", "dbo.Tb_CFDI_InvoiceTransferInformation_Goods");
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos", new[] { "CFDI_InvoiceTransferInformation_GoodsId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsdentificationGuides", new[] { "CFDI_InvoiceTransferInformation_GoodsId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", new[] { "CvesTransporteId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", new[] { "CFDI_InvoiceTransferInformation_GoodsId_FK" });
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "NumPiezas");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "PesoTara");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "PesoNeto");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "PesoBruto");
            DropTable("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsPedimentos");
            DropTable("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsdentificationGuides");
            DropTable("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported");
        }
    }
}
