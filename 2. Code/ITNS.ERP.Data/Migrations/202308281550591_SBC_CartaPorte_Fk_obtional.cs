namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CartaPorte_Fk_obtional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "UnitOfMeasureId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "CountryOriginOrDestinationId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "ViaEntradaSalidaId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK", c => c.Int());
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK", c => c.Int());
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "ViaEntradaSalidaId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "CountryOriginOrDestinationId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "UnitOfMeasureId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK");
        }
    }
}
