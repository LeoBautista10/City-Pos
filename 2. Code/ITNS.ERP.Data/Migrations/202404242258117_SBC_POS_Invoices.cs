namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_Invoices : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSInvoice",
                c => new
                    {
                        SA_POSId_FK = c.Int(nullable: false),
                        InvoiceId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SA_POSId_FK)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.InvoiceId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .Index(t => t.SA_POSId_FK)
                .Index(t => t.InvoiceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSInvoice", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_SA_POSInvoice", "InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_SA_POSInvoice", new[] { "InvoiceId_FK" });
            DropIndex("dbo.Tb_SA_POSInvoice", new[] { "SA_POSId_FK" });
            DropTable("dbo.Tb_SA_POSInvoice");
        }
    }
}
