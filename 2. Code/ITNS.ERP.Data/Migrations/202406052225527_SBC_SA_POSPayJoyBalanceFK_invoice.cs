namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SA_POSPayJoyBalanceFK_invoice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoiceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoiceId_FK");
            AddForeignKey("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "CFDI_InvoiceId_FK" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "CFDI_InvoiceId_FK");
        }
    }
}
