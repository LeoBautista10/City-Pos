namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class kpi_expense_totalotherPol : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Kpi_Expense", "TotalOtherPol", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Kpi_Expense", "TotalOtherPol");
        }
    }
}
