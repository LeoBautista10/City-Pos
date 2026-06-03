namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_totales_tb_cfdi_taxes : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "Total", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "IvaTotal", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "IvaTotal");
            DropColumn("dbo.Tb_CFDI_InvoiceItemTaxes", "Total");
        }
    }
}
