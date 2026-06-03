namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TypeInvoice_in_PO : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_TypeInvoiceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_TypeInvoiceId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoiceProvider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoiceProvider");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_TypeInvoiceId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_TypeInvoiceId_FK");
        }
    }
}
