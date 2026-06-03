namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MassTransferExpense : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_TypeInvoiceProvider", "NoExpense", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Tran_MassTransfer", "Cat_TypeInvoiceProviderId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Tran_MassTransfer", "Cat_TypeInvoiceProviderId_FK");
            AddForeignKey("dbo.Tb_Tran_MassTransfer", "Cat_TypeInvoiceProviderId_FK", "dbo.Tb_Sys_TypeInvoiceProvider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Tran_MassTransfer", "Cat_TypeInvoiceProviderId_FK", "dbo.Tb_Sys_TypeInvoiceProvider");
            DropIndex("dbo.Tb_Tran_MassTransfer", new[] { "Cat_TypeInvoiceProviderId_FK" });
            DropColumn("dbo.Tb_Tran_MassTransfer", "Cat_TypeInvoiceProviderId_FK");
            DropColumn("dbo.Tb_Sys_TypeInvoiceProvider", "NoExpense");
        }
    }
}
