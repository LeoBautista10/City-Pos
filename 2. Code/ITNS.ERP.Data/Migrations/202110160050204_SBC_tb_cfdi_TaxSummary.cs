namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_cfdi_TaxSummary : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "InvoiceTaxSummary", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "InvoiceTaxSummary");
        }
    }
}
