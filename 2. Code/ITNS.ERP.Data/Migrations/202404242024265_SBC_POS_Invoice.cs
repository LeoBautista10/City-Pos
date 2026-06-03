namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_Invoice : DbMigration
    {
        public override void Up()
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.CFDI_Invoice_Id)
                .ForeignKey("dbo.Tb_SA_POS", t => t.Id)
                .Index(t => t.Id)
                .Index(t => t.CFDI_Invoice_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SA_POSInvoice", "Id", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.SA_POSInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.SA_POSInvoice", new[] { "CFDI_Invoice_Id" });
            DropIndex("dbo.SA_POSInvoice", new[] { "Id" });
            DropTable("dbo.SA_POSInvoice");
        }
    }
}
