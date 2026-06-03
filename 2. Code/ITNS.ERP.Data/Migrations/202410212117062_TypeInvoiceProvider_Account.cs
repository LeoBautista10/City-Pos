namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TypeInvoiceProvider_Account : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_AccountExpense_Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_AccountExpense_Id_FK");
            AddForeignKey("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_AccountExpense_Id_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_AccountExpense_Id_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Sys_TypeInvoiceProvider", new[] { "Cat_AccountExpense_Id_FK" });
            DropColumn("dbo.Tb_Sys_TypeInvoiceProvider", "Cat_AccountExpense_Id_FK");
        }
    }
}
