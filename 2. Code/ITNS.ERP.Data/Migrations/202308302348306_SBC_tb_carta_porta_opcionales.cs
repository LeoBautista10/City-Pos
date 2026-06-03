namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_carta_porta_opcionales : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "TipoEmbalajeId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "CurrencyId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Dimensiones", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "TipoEmbalajeId_FK", c => c.Int());
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CurrencyId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "TipoEmbalajeId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CurrencyId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "CurrencyId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "TipoEmbalajeId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CurrencyId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "TipoEmbalajeId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Dimensiones", c => c.String(nullable: false, maxLength: 120));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CurrencyId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "TipoEmbalajeId_FK");
        }
    }
}
