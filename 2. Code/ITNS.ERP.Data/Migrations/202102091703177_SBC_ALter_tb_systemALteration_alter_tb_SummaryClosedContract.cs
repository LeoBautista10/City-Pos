namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ALter_tb_systemALteration_alter_tb_SummaryClosedContract : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "LastSaleDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "DateLastPaidSale", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "SaleCurrency_USD", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_USD", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "SaleCurrency_EUR", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_EUR", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "SaleCurrency_MXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_MXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "NumberOfSales", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSalesPaidFull", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "NumberPaidSales", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "AverageCollectionDays", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "CostKG", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "CostTotalKG", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "WeightedSalPriceKGMXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "LossGain_Money", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "CostFinancing", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Financing", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "MarineInsurance", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Insurance", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Insurance");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "MarineInsurance");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Financing");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "CostFinancing");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "LossGain_Money");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "WeightedSalPriceKGMXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "CostTotalKG");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "CostKG");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "AverageCollectionDays");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "NumberPaidSales");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSalesPaidFull");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "NumberOfSales");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_MXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "SaleCurrency_MXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_EUR");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "SaleCurrency_EUR");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_USD");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "SaleCurrency_USD");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "DateLastPaidSale");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "LastSaleDate");
        }
    }
}
