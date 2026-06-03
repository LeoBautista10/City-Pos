namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_col_zeroRate_tb_cfdi_invoice_cfdi_invoice_item : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "ZeroRate", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_CFDI_InvoiceItem", "ZeroRate", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_InvoiceItem", "ZeroRate");
            DropColumn("dbo.Tb_CFDI_Invoice", "ZeroRate");
        }
    }
}
