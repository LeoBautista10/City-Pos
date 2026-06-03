namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class INV_Retencion_Local : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "Retention_Local", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_Invoice", "RetentionRate_Local", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_CFDI_Invoice", "RetentionAmount_Local", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_CFDI_Invoice", "Cat_ValueTaxes_RL_Id_FK", c => c.Int());
            AddColumn("dbo.Tb_CFDI_InvoiceItem", "RetentionLocalAmount", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "InvRetencionLocal", c => c.Boolean());
            CreateIndex("dbo.Tb_CFDI_Invoice", "Cat_ValueTaxes_RL_Id_FK");
            AddForeignKey("dbo.Tb_CFDI_Invoice", "Cat_ValueTaxes_RL_Id_FK", "dbo.Tb_Cat_ValueTaxes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Invoice", "Cat_ValueTaxes_RL_Id_FK", "dbo.Tb_Cat_ValueTaxes");
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "Cat_ValueTaxes_RL_Id_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "InvRetencionLocal");
            DropColumn("dbo.Tb_CFDI_InvoiceItem", "RetentionLocalAmount");
            DropColumn("dbo.Tb_CFDI_Invoice", "Cat_ValueTaxes_RL_Id_FK");
            DropColumn("dbo.Tb_CFDI_Invoice", "RetentionAmount_Local");
            DropColumn("dbo.Tb_CFDI_Invoice", "RetentionRate_Local");
            DropColumn("dbo.Tb_CFDI_Invoice", "Retention_Local");
        }
    }
}
