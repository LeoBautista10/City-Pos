namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CartaPorte_columns_optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", new[] { "CvesTransporteId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "Street", c => c.String(maxLength: 100));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "Colony", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", "CvesTransporteId_FK", c => c.Int());
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Descripcion", c => c.String(nullable: false, maxLength: 1000));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", "CvesTransporteId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", new[] { "CvesTransporteId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "Descripcion", c => c.String(nullable: false, maxLength: 600));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", "CvesTransporteId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "Colony", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "Street", c => c.String(nullable: false, maxLength: 100));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_GoodsQuantityTransported", "CvesTransporteId_FK");
        }
    }
}
