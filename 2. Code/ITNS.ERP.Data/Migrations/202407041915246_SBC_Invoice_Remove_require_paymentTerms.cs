namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Invoice_Remove_require_paymentTerms : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "Cat_PaymentTermsId_FK" });
            AlterColumn("dbo.Tb_CFDI_Invoice", "Cat_PaymentTermsId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_Invoice", "Cat_PaymentTermsId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "Cat_PaymentTermsId_FK" });
            AlterColumn("dbo.Tb_CFDI_Invoice", "Cat_PaymentTermsId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_CFDI_Invoice", "Cat_PaymentTermsId_FK");
        }
    }
}
