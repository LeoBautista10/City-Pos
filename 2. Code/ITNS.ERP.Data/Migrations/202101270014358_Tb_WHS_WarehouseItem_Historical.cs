namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tb_WHS_WarehouseItem_Historical : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Lot", c => c.String(nullable: false));
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "PO", c => c.String(nullable: false));
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "SpecificCost", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Subtotal", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Subtotal");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "SpecificCost");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "PO");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Lot");
            DropColumn("dbo.Tb_WHS_WarehouseItem_Historical", "Id");
        }
    }
}
