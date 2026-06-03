namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_WHS_LOT_add_BoxAverageWeight : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse_LotItem", "BoxAverangeWeight", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_Warehouse_LotItem", "BoxAverangeWeight");
        }
    }
}
