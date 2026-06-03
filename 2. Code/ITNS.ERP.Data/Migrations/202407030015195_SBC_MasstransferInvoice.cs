namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_MasstransferInvoice : DbMigration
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
                .ForeignKey("dbo.Tb_Tran_MassTransfer", t => t.MassTransferId_FK)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.MassTransferId_FK)
                .Index(t => new { t.MassTransferId_FK, t.Cfdi_InvoiceId_FK }, unique: true);
            
            AddColumn("dbo.Tb_Tran_MassTransfer", "RequireInvoiceTraslate", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.Tb_Tran_MassTransferInvoice", "MassTransferId_FK", "dbo.Tb_Tran_MassTransfer");
            DropIndex("dbo.Tb_Tran_MassTransferInvoice", new[] { "MassTransferId_FK", "Cfdi_InvoiceId_FK" });
            DropColumn("dbo.Tb_Tran_MassTransfer", "RequireInvoiceTraslate");
            DropTable("dbo.Tb_Tran_MassTransferInvoice");
        }
    }
}
