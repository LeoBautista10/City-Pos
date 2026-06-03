namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CostFree_RequestQuotationPurchasesItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "CostFree", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "CostFreeOnBoard", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "AmountQuoted", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "CalculationOfMaterial", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation", "SalePrice", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Engineer", "Cost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Process", "PiecesPerPresentation", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase", "ExchangeRate", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalCostProduction", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "SellingExpense", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "SellingExpensePercentage", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "AdmonExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "AdmonExpensesPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "OtherExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "OtherExpensesPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "FinancialExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "FinancialExpensesPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalExpensesSalesAdmon", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalUnitCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "FinancingRate", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "CostFinancing", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "DesiredProfit", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "MonthlyValueProject", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "MonthlyProfitProject", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "UnitSellingPrice", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "UnitSellingPriceUSD", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "Max", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "Min", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "SellingExpense", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "AdmonExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "OtherExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "FinancialExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "DesiredProfit", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "FinancingRate", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "FinancingRate", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "DesiredProfit", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "FinancialExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "OtherExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "AdmonExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon", "SellingExpense", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "Min", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "Max", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "UnitSellingPriceUSD", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "UnitSellingPrice", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "MonthlyProfitProject", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "MonthlyValueProject", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "DesiredProfit", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "CostFinancing", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "FinancingRate", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalUnitCost", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalCost", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalExpensesSalesAdmon", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "FinancialExpensesPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "FinancialExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "OtherExpensesPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "OtherExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "AdmonExpensesPercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "AdmonExpenses", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "SellingExpensePercentage", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "SellingExpense", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Quoter", "TotalCostProduction", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase", "ExchangeRate", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Process", "PiecesPerPresentation", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Engineer", "Cost", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation", "SalePrice", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "CalculationOfMaterial", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "AmountQuoted", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "CostFreeOnBoard", c => c.Decimal(precision: 18, scale: 2));
            DropColumn("dbo.Tb_RQ_RequestQuotation_Purchase_Item", "CostFree");
        }
    }
}
