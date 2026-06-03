namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_whs_historical_add_id_primary_key : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical");
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int(nullable: false, identity:true));
            AddPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical", new[] { "Id", "Year", "Month", "Day", "WHS_WarehouseItemId_FK" });
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id");
            AddPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical", new[] { "Year", "Month", "Day", "WHS_WarehouseItemId_FK" });
        }
    }
}
