namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_customer_add_PDFInvoiceTaxDetail : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "PDFInvoiceTaxDetail", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Customer", "PDFInvoiceTaxDetail");
        }
    }
}
