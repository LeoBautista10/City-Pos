namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_tables_KPI_EXPENSE : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Kpi_ExpensePO",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Kpi_ExpenseId_FK = c.Int(nullable: false),
                        PurchaseOrderId_FK = c.Int(nullable: false),
                        TotalKG = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalExpense = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExpenseKG = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Kpi_Expense", t => t.Kpi_ExpenseId_FK)
                .ForeignKey("dbo.Tb_PO_PurchaseOrder", t => t.PurchaseOrderId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Kpi_ExpenseId_FK)
                .Index(t => t.PurchaseOrderId_FK)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_Kpi_Expense",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Year = c.Int(nullable: false),
                        Month = c.Int(nullable: false),
                        ExpenseAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SaleAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InventoryAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TransitAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalNotApply = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalSinPO = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_Kpi_ExpenseArt",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Kpi_ExpensePOId_FK = c.Int(nullable: false),
                        ArticleId_FK = c.Int(nullable: false),
                        UnitCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NewUnitCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Type = c.Int(nullable: false),
                        TotalKG = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_FK)
                .ForeignKey("dbo.Tb_Kpi_ExpensePO", t => t.Kpi_ExpensePOId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Kpi_ExpensePOId_FK)
                .Index(t => t.ArticleId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Kpi_ExpensePO", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Kpi_ExpensePO", "PurchaseOrderId_FK", "dbo.Tb_PO_PurchaseOrder");
            DropForeignKey("dbo.Tb_Kpi_ExpenseArt", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Kpi_ExpenseArt", "Kpi_ExpensePOId_FK", "dbo.Tb_Kpi_ExpensePO");
            DropForeignKey("dbo.Tb_Kpi_ExpenseArt", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Kpi_ExpensePO", "Kpi_ExpenseId_FK", "dbo.Tb_Kpi_Expense");
            DropForeignKey("dbo.Tb_Kpi_Expense", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Kpi_ExpenseArt", new[] { "Created_User" });
            DropIndex("dbo.Tb_Kpi_ExpenseArt", new[] { "ArticleId_FK" });
            DropIndex("dbo.Tb_Kpi_ExpenseArt", new[] { "Kpi_ExpensePOId_FK" });
            DropIndex("dbo.Tb_Kpi_Expense", new[] { "Created_User" });
            DropIndex("dbo.Tb_Kpi_ExpensePO", new[] { "Created_User" });
            DropIndex("dbo.Tb_Kpi_ExpensePO", new[] { "PurchaseOrderId_FK" });
            DropIndex("dbo.Tb_Kpi_ExpensePO", new[] { "Kpi_ExpenseId_FK" });
            DropTable("dbo.Tb_Kpi_ExpenseArt");
            DropTable("dbo.Tb_Kpi_Expense");
            DropTable("dbo.Tb_Kpi_ExpensePO");
        }
    }
}
