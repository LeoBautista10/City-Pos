namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CartaPorte_ResidenciaFiscalId_FK_optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", new[] { "ResidenciaFiscalId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "ResidenciaFiscalId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "ResidenciaFiscalId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", new[] { "ResidenciaFiscalId_FK" });
            AlterColumn("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "ResidenciaFiscalId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "ResidenciaFiscalId_FK");
        }
    }
}
