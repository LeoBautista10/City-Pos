namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_LFI_CN : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CFDI_CreditNoteExtraInfo",
                c => new
                    {
                        CFDI_InvoiceItemId_FK = c.Int(nullable: false),
                        TotalCases = c.Int(nullable: false),
                        AvgWeight = c.Decimal(nullable: false, precision: 18, scale: 2),
                        WarehouseLotItemId_FK = c.Int(),
                    })
                .PrimaryKey(t => t.CFDI_InvoiceItemId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WarehouseLotItemId_FK)
                .ForeignKey("dbo.Tb_CFDI_InvoiceItem", t => t.CFDI_InvoiceItemId_FK)
                .Index(t => t.CFDI_InvoiceItemId_FK)
                .Index(t => t.WarehouseLotItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_CreditNoteExtraInfo", "CFDI_InvoiceItemId_FK", "dbo.Tb_CFDI_InvoiceItem");
            DropForeignKey("dbo.Tb_CFDI_CreditNoteExtraInfo", "WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropIndex("dbo.Tb_CFDI_CreditNoteExtraInfo", new[] { "WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_CFDI_CreditNoteExtraInfo", new[] { "CFDI_InvoiceItemId_FK" });
            DropTable("dbo.Tb_CFDI_CreditNoteExtraInfo");
        }
    }
}
