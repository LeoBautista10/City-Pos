namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TrasnFerInvoice_mastrasnfer_remove_fk : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_Tran_MassTransfer");
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransferId_FK", "Cfdi_InvoiceId_FK" });
            DropPrimaryKey("dbo.Tb_Tran_MassTransferInvoice");
            AddColumn("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransferId_FK", "Cfdi_InvoiceId_FK" });
            CreateIndex("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id");
            CreateIndex("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id");
            AddForeignKey("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice", "Id");
            AddForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id", "dbo.Tb_Tran_MassTransfer", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id", "dbo.Tb_Tran_MassTransfer");
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "CFDI_Invoice_Id" });
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransfer_Id" });
            DropPrimaryKey("dbo.Tb_Tran_MassTransferInvoice");
            DropColumn("dbo.Tb_Tran_MassTransferInvoice", "CFDI_Invoice_Id");
            DropColumn("dbo.Tb_Tran_MassTransferInvoice", "MassTransfer_Id");
            AddPrimaryKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK");
            CreateIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransferId_FK", "Cfdi_InvoiceId_FK" }, unique: true);
            AddForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_Tran_MassTransfer", "Id");
            AddForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_CFDI_Invoice", "Id");
        }
    }
}
