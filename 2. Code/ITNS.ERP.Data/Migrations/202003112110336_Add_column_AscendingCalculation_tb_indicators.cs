namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_column_AscendingCalculation_tb_indicators : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_Indicators", "AscendingCalculation", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sys_Indicators", "AscendingCalculation");
        }
    }
}
