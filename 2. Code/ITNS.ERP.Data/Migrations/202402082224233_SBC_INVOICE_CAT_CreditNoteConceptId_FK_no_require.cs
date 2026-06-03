namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_INVOICE_CAT_CreditNoteConceptId_FK_no_require : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "CAT_CreditNoteConceptId_FK" });
            AlterColumn("dbo.Tb_CFDI_Invoice", "CAT_CreditNoteConceptId_FK", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_Invoice", "CAT_CreditNoteConceptId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_CFDI_Invoice", new[] { "CAT_CreditNoteConceptId_FK" });
            AlterColumn("dbo.Tb_CFDI_Invoice", "CAT_CreditNoteConceptId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_CFDI_Invoice", "CAT_CreditNoteConceptId_FK");
        }
    }
}
