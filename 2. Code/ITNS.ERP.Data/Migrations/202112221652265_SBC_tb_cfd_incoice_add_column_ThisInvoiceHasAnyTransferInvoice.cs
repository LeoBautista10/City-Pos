namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_cfd_incoice_add_column_ThisInvoiceHasAnyTransferInvoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Invoice", "ThisInvoiceHasAnyTransferInvoice", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Invoice", "ThisInvoiceHasAnyTransferInvoice");
        }
    }
}
