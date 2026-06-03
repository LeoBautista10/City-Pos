namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BMH_Tb_WHS_WarehouseItem_Historical : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical");
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical", "Id");
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical");
            AlterColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.Tb_WHS_WarehouseItem_Historical", new[] { "Id", "Year", "Month", "Day", "WHS_WarehouseItemId_FK" });
        }
    }
}
