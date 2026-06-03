namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PPInvoiceBranch : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PP_InvoiceBranch",
                c => new
                    {
                        PP_InvoiceId_FK = c.Int(nullable: false),
                        War_WarehouseId_FK = c.Int(nullable: false),
                        Expense_Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => new { t.PP_InvoiceId_FK, t.War_WarehouseId_FK })
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.War_WarehouseId_FK)
                .ForeignKey("dbo.Tb_PP_Invoice", t => t.PP_InvoiceId_FK)
                .Index(t => t.PP_InvoiceId_FK)
                .Index(t => t.War_WarehouseId_FK);
            
            AddColumn("dbo.Tb_Bk_Transaction", "Cat_RetailPaymentMethodId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Bk_Transaction", "Cat_RetailPaymentMethodId_FK");
            AddForeignKey("dbo.Tb_Bk_Transaction", "Cat_RetailPaymentMethodId_FK", "dbo.Tb_Cat_RetailPaymentMethod", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "Cat_RetailPaymentMethodId_FK", "dbo.Tb_Cat_RetailPaymentMethod");
            DropForeignKey("dbo.Tb_PP_InvoiceBranch", "PP_InvoiceId_FK", "dbo.Tb_PP_Invoice");
            DropForeignKey("dbo.Tb_PP_InvoiceBranch", "War_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_PP_InvoiceBranch", new[] { "War_WarehouseId_FK" });
            DropIndex("dbo.Tb_PP_InvoiceBranch", new[] { "PP_InvoiceId_FK" });
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "Cat_RetailPaymentMethodId_FK" });
            DropColumn("dbo.Tb_Bk_Transaction", "Cat_RetailPaymentMethodId_FK");
            DropTable("dbo.Tb_PP_InvoiceBranch");
        }
    }
}
