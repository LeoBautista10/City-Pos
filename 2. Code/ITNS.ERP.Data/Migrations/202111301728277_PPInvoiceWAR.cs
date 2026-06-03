namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPInvoiceWAR : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_InvoiceWAR",
                c => new
                    {
                        PP_CN_InvoiceId_FK = c.Int(nullable: false),
                        PO_PurchaseOrderId_FK = c.Int(nullable: false),
                        CaT_ArticleId_FK = c.Int(nullable: false),
                        KG_Day = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Expense_Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                    })
                .PrimaryKey(t => new { t.PP_CN_InvoiceId_FK, t.PO_PurchaseOrderId_FK })
                .ForeignKey("dbo.Tb_Cat_Article", t => t.CaT_ArticleId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_CN_InvoiceId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.PP_CN_InvoiceId_FK)
                .Index(t => t.PO_PurchaseOrderId_FK)
                .Index(t => t.CaT_ArticleId_FK);
            
            AddColumn("dbo.Tb_PP_Invoice", "STARTWarehouseDate", c => c.DateTime());
            AddColumn("dbo.Tb_PP_Invoice", "ENDWarehouseDate", c => c.DateTime());
            AddColumn("dbo.Tb_PP_Invoice", "WarehouseId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PP_Invoice", "WarehouseId_FK");
            AddForeignKey("dbo.Tb_PP_Invoice", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_PP_InvoiceWAR", "PO_PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropForeignKey("dbo.Tb_PP_InvoiceWAR", "PP_CN_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_InvoiceWAR", "CaT_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_PP_InvoiceWAR", new[] { "CaT_ArticleId_FK" });
            DropIndex("dbo.Tb_PP_InvoiceWAR", new[] { "PO_PurchaseOrderId_FK" });
            DropIndex("dbo.Tb_PP_InvoiceWAR", new[] { "PP_CN_InvoiceId_FK" });
            DropIndex("dbo.Tb_PP_Invoice", new[] { "WarehouseId_FK" });
            DropColumn("dbo.Tb_PP_Invoice", "WarehouseId_FK");
            DropColumn("dbo.Tb_PP_Invoice", "ENDWarehouseDate");
            DropColumn("dbo.Tb_PP_Invoice", "STARTWarehouseDate");
            DropTable("dbo.Tb_PP_InvoiceWAR");
        }
    }
}
