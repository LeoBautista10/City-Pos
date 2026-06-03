namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class valueTaxesIVA : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "Iva", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "IvaValue", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_ValueTaxes", "Iva", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_ValueTaxes", "IvaValue", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_ValueTaxes", "IvaValue");
            DropColumn("dbo.Tb_Cat_ValueTaxes", "Iva");
            DropColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "IvaValue");
            DropColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "Iva");
        }
    }
}
