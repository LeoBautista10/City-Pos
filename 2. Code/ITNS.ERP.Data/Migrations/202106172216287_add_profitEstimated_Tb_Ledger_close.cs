namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_profitEstimated_Tb_Ledger_close : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "ProfitEstimated", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "ProfitEstimated");
        }
    }
}
