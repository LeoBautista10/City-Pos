namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CfdiManual_ADDColumns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Manual", "UUID_New", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_CFDI_Manual", "CFDI_InvoiceId_FK", c => c.Int());
            AddColumn("dbo.Tb_CFDI_Manual", "InvoiceStatusId_FK", c => c.Int(nullable: false,defaultValue:7));
            AddColumn("dbo.Tb_CFDI_Manual", "Cat_TypeInvoiceId_FK", c => c.Int(nullable: false,defaultValue:3));
            AddColumn("dbo.Tb_CFDI_Manual", "IsCancellation", c => c.Boolean(nullable: false,defaultValue:false));
            CreateIndex("dbo.Tb_CFDI_Manual", "CFDI_InvoiceId_FK");
            CreateIndex("dbo.Tb_CFDI_Manual", "InvoiceStatusId_FK");
            CreateIndex("dbo.Tb_CFDI_Manual", "Cat_TypeInvoiceId_FK");
            AddForeignKey("dbo.Tb_CFDI_Manual", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice", "Id");
            AddForeignKey("dbo.Tb_CFDI_Manual", "InvoiceStatusId_FK", "dbo.Tb_Sys_InvoiceStatus", "Id");
            AddForeignKey("dbo.Tb_CFDI_Manual", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoice", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_Manual", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoice");
            DropForeignKey("dbo.Tb_CFDI_Manual", "InvoiceStatusId_FK", "dbo.Tb_Sys_InvoiceStatus");
            DropForeignKey("dbo.Tb_CFDI_Manual", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropIndex("dbo.Tb_CFDI_Manual", new[] { "Cat_TypeInvoiceId_FK" });
            DropIndex("dbo.Tb_CFDI_Manual", new[] { "InvoiceStatusId_FK" });
            DropIndex("dbo.Tb_CFDI_Manual", new[] { "CFDI_InvoiceId_FK" });
            DropColumn("dbo.Tb_CFDI_Manual", "IsCancellation");
            DropColumn("dbo.Tb_CFDI_Manual", "Cat_TypeInvoiceId_FK");
            DropColumn("dbo.Tb_CFDI_Manual", "InvoiceStatusId_FK");
            DropColumn("dbo.Tb_CFDI_Manual", "CFDI_InvoiceId_FK");
            DropColumn("dbo.Tb_CFDI_Manual", "UUID_New");
        }
    }
}
