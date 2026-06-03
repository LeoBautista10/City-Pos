namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Kpi_BranchExpense : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Kpi_BranchExpense",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Sys_TypeInvoiceProviderId_FK = c.Int(nullable: false),
                        War_WarehouseId_FK = c.Int(nullable: false),
                        Expense_Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Date_Expense = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.War_WarehouseId_FK)
                .ForeignKey("dbo.Tb_Sys_TypeInvoiceProvider", t => t.Sys_TypeInvoiceProviderId_FK)
                .Index(t => t.Sys_TypeInvoiceProviderId_FK)
                .Index(t => t.War_WarehouseId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Kpi_BranchExpense", "Sys_TypeInvoiceProviderId_FK", "dbo.Tb_Sys_TypeInvoiceProvider");
            DropForeignKey("dbo.Tb_Kpi_BranchExpense", "War_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_Kpi_BranchExpense", new[] { "War_WarehouseId_FK" });
            DropIndex("dbo.Tb_Kpi_BranchExpense", new[] { "Sys_TypeInvoiceProviderId_FK" });
            DropTable("dbo.Tb_Kpi_BranchExpense");
        }
    }
}
