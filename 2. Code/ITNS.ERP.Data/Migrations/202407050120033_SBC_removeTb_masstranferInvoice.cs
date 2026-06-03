namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_removeTb_masstranferInvoice : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id", "dbo.Tb_Tran_MassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransfer_Id" });
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "CFDI_Invoice_Id" });
            DropTable("dbo.Tb_Tran_MassTransferInvoice");
        }
        
        public override void Down()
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
                        MassTransfer_Id = c.Int(nullable: false),
                        CFDI_Invoice_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.MassTransferId_FK, t.Cfdi_InvoiceId_FK });
            
            CreateIndex("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id");
            CreateIndex("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id");
            AddForeignKey("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice", "Id");
            AddForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id", "dbo.Tb_Tran_MassTransfer", "Id");
        }
    }
}
