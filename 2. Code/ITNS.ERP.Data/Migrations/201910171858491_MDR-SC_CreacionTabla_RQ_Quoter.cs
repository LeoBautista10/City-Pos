namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_CreacionTabla_RQ_Quoter : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_RQ_RequestQuotation_Quoter",
                c => new
                    {
                        RequestQuotationId_FK = c.Int(nullable: false),
                        TotalCostProduction = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SellingExpense = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SellingExpensePercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AdmonExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AdmonExpensesPercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OtherExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OtherExpensesPercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinancialExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinancialExpensesPercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalExpensesSalesAdmon = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalUnitCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreditDays = c.Int(nullable: false),
                        FinancingRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CostFinancing = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DesiredProfit = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MonthlyValueProject = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MonthlyProfitProject = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UnitSellingPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Max = c.Decimal(precision: 18, scale: 2),
                        Min = c.Decimal(precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.RequestQuotationId_FK)
                .ForeignKey("dbo.Tb_RQ_RequestQuotation", t => t.RequestQuotationId_FK)
                .Index(t => t.RequestQuotationId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_RQ_RequestQuotation_Quoter", "RequestQuotationId_FK", "dbo.Tb_RQ_RequestQuotation");
            DropIndex("dbo.Tb_RQ_RequestQuotation_Quoter", new[] { "RequestQuotationId_FK" });
            DropTable("dbo.Tb_RQ_RequestQuotation_Quoter");
        }
    }
}
