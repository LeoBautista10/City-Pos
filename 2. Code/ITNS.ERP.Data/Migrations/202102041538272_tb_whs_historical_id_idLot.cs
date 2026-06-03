namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_whs_historical_id_idLot : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "ID_Lot", c => c.Int());
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int());
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "ID_Lot");
        }
    }
}
