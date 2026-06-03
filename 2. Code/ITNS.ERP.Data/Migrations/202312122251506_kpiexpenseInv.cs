namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class kpiexpenseInv : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Kpi_ExpenseArt", "TotalEXInv", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Kpi_ExpenseArt", "TotalEXInv");
        }
    }
}
