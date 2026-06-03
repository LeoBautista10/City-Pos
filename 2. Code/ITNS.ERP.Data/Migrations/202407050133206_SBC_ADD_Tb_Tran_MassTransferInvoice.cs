namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ADD_Tb_Tran_MassTransferInvoice : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Tran_MassTransferInvoice",
                c => new
                    {
                        MassTransferId_FK = c.Int(nullable: false),
                        Cfdi_InvoiceId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.MassTransferId_FK)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.Cfdi_InvoiceId_FK)
                .ForeignKey("dbo.Tb_Tran_MassTransfer", t => t.MassTransferId_FK)
                .Index(t => t.MassTransferId_FK)
                .Index(t => t.Cfdi_InvoiceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_Tran_MassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "Cfdi_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "Cfdi_InvoiceId_FK" });
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransferId_FK" });
            DropTable("dbo.Tb_Tran_MassTransferInvoice");
        }
    }
}
