namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Remates_colunms : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_ConvertProductClearance", "TotalItems", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_WHS_ConvertProductClearance", "NewAverageCost", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_ConvertProductClearance", "NewAverageCost");
            DropColumn("dbo.Tb_WHS_ConvertProductClearance", "TotalItems");
        }
    }
}
