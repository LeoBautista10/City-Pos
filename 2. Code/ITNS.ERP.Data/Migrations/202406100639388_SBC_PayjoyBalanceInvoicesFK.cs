namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PayjoyBalanceInvoicesFK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePOCommisionId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePACComissionId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePOCommisionId_FK");
            CreateIndex("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePACComissionId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePACComissionId_FK", "dbo.Tb_CFDI_Invoice", "Id");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePOCommisionId_FK", "dbo.Tb_CFDI_Invoice", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePOCommisionId_FK", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePACComissionId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "CFDI_InvoicePACComissionId_FK" });
            DropIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "CFDI_InvoicePOCommisionId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePACComissionId_FK");
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoicePOCommisionId_FK");
        }
    }
}
