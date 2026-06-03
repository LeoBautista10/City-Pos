namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_column_ImportRequest_tb_cfd_invoiceItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_InvoiceItem", "ImportRequest", c => c.String());
            DropColumn("dbo.Tb_CFDI_Invoice", "ImportRequest");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "ImportRequest", c => c.String(maxLength: 25));
            DropColumn("dbo.Tb_CFDI_InvoiceItem", "ImportRequest");
        }
    }
}
