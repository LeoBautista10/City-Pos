namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_remove_pos_invoice : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SA_POSInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.SA_POSInvoice", "Id", "dbo.Tb_SA_POS");
            DropIndex("dbo.SA_POSInvoice", new[] { "Id" });
            DropIndex("dbo.SA_POSInvoice", new[] { "CFDI_Invoice_Id" });
            DropTable("dbo.SA_POSInvoice");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.SA_POSInvoice",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        SA_POSId_FK = c.Int(nullable: false),
                        InvoiceId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        CFDI_Invoice_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.SA_POSInvoice", "CFDI_Invoice_Id");
            CreateIndex("dbo.SA_POSInvoice", "Id");
            AddForeignKey("dbo.SA_POSInvoice", "Id", "dbo.Tb_SA_POS", "Id");
            AddForeignKey("dbo.SA_POSInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice", "Id");
        }
    }
}
