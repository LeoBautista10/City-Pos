namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PreInventory : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_PreInventoryProgram",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.String(nullable: false, maxLength: 300),
                        PreInventory_ScheduleId_Fk = c.Int(nullable: false),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Week = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_PreInventory_Schedule", t => t.PreInventory_ScheduleId_Fk)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.PreInventory_ScheduleId_Fk)
                .Index(t => t.WHS_WarehouseId_FK);
            
            CreateTable(
                "dbo.Tb_Inv_PreInventoryPorgram_Inventory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PreInventoryProgramId_Fk = c.Int(nullable: false),
                        InventoryId_Fk = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.InventoryId_Fk)
                .ForeignKey("dbo.Tb_Inv_PreInventoryProgram", t => t.PreInventoryProgramId_Fk)
                .Index(t => t.PreInventoryProgramId_Fk)
                .Index(t => t.InventoryId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_PreInventoryProgram", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Inv_PreInventoryProgram", "PreInventory_ScheduleId_Fk", "dbo.Tb_Cat_PreInventory_Schedule");
            DropForeignKey("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "PreInventoryProgramId_Fk", "dbo.Tb_Inv_PreInventoryProgram");
            DropForeignKey("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "InventoryId_Fk", "dbo.Tb_Inv_Inventory");
            DropIndex("dbo.Tb_Inv_PreInventoryPorgram_Inventory", new[] { "InventoryId_Fk" });
            DropIndex("dbo.Tb_Inv_PreInventoryPorgram_Inventory", new[] { "PreInventoryProgramId_Fk" });
            DropIndex("dbo.Tb_Inv_PreInventoryProgram", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_Inv_PreInventoryProgram", new[] { "PreInventory_ScheduleId_Fk" });
            DropTable("dbo.Tb_Inv_PreInventoryPorgram_Inventory");
            DropTable("dbo.Tb_Inv_PreInventoryProgram");
        }
    }
}
