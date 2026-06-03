namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_tb_SummaryClosedCOntract_rename_columns : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_USD_Weighted", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_EUR_Weighted", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_USD");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_EUR");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_EUR", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_USD", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_EUR_Weighted");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "TotalSales_USD_Weighted");
        }
    }
}
