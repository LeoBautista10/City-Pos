namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_PO_SummaryClosedContracts_add_columns_credit_insurance : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "CreditInsurance_SubtotalMXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "CreditInsurance_TaxMXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_PO_SummaryClosedContracts", "CreditInsurance_TotalMXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "CreditInsurance_TotalMXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "CreditInsurance_TaxMXN");
            DropColumn("dbo.Tb_PO_SummaryClosedContracts", "CreditInsurance_SubtotalMXN");
        }
    }
}
