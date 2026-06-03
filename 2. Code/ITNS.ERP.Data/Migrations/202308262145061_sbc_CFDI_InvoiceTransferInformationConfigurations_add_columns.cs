namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sbc_CFDI_InvoiceTransferInformationConfigurations_add_columns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "InternationalTransport", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "EntradaSalidaMerc", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK");
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK", "dbo.Tb_Cat_Country", "Id");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK", "dbo.Tb_Sys_SAT_CPorte_CveTransporte", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK", "dbo.Tb_Sys_SAT_CPorte_CveTransporte");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK", "dbo.Tb_Cat_Country");
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "ViaEntradaSalidaId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "CountryOriginOrDestinationId_FK" });
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "ViaEntradaSalidaId_FK");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "CountryOriginOrDestinationId_FK");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "EntradaSalidaMerc");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "InternationalTransport");
        }
    }
}
