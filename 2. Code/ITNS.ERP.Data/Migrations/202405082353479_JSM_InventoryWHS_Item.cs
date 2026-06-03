namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_InventoryWHS_Item : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_InventoryWHS_Item",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        WHS_ItemId_Fk = c.Int(nullable: false),
                        CurrentQuantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.Inv_InventoryId_FK)
                .ForeignKey("dbo.Tb_WHS_WarehouseItem", t => t.WHS_ItemId_Fk)
                .Index(t => t.Inv_InventoryId_FK)
                .Index(t => t.WHS_ItemId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_InventoryWHS_Item", "WHS_ItemId_Fk", "dbo.Tb_WHS_WarehouseItem");
            DropForeignKey("dbo.Tb_InventoryWHS_Item", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropIndex("dbo.Tb_InventoryWHS_Item", new[] { "WHS_ItemId_Fk" });
            DropIndex("dbo.Tb_InventoryWHS_Item", new[] { "Inv_InventoryId_FK" });
            DropTable("dbo.Tb_InventoryWHS_Item");
        }
    }
}
