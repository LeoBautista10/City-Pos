namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BankBranchRelation : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_BK_BankTransactionBranch",
                c => new
                    {
                        Bank_FileId_FK = c.Int(nullable: false),
                        War_WarehouseId_FK = c.Int(nullable: false),
                        Expense_Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => new { t.Bank_FileId_FK, t.War_WarehouseId_FK })
                .ForeignKey("dbo.Tb_BK_BankFile", t => t.Bank_FileId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.War_WarehouseId_FK)
                .Index(t => t.Bank_FileId_FK)
                .Index(t => t.War_WarehouseId_FK);
            
            AddColumn("dbo.Tb_BK_BankFile", "Cat_TypeInvoiceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_BK_BankFile", "Cat_TypeInvoiceId_FK");
            AddForeignKey("dbo.Tb_BK_BankFile", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoiceProvider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_BK_BankTransactionBranch", "War_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_BK_BankTransactionBranch", "Bank_FileId_FK", "dbo.Tb_BK_BankFile");
            DropForeignKey("dbo.Tb_BK_BankFile", "Cat_TypeInvoiceId_FK", "dbo.Tb_Sys_TypeInvoiceProvider");
            DropIndex("dbo.Tb_BK_BankFile", new[] { "Cat_TypeInvoiceId_FK" });
            DropIndex("dbo.Tb_BK_BankTransactionBranch", new[] { "War_WarehouseId_FK" });
            DropIndex("dbo.Tb_BK_BankTransactionBranch", new[] { "Bank_FileId_FK" });
            DropColumn("dbo.Tb_BK_BankFile", "Cat_TypeInvoiceId_FK");
            DropTable("dbo.Tb_BK_BankTransactionBranch");
        }
    }
}
