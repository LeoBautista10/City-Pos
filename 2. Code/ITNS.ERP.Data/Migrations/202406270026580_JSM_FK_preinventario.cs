namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_FK_preinventario : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Inv_PreInventoryProgram", "PreInventory_ScheduleId_Fk", "dbo.Tb_Cat_PreInventory_Schedule");
            DropIndex("dbo.Tb_Inv_PreInventoryProgram", new[] { "PreInventory_ScheduleId_Fk" });
            AddColumn("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "PreInventory_ScheduleId_Fk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "PreInventory_ScheduleId_Fk");
            AddForeignKey("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "PreInventory_ScheduleId_Fk", "dbo.Tb_Cat_PreInventory_Schedule", "Id");
            DropColumn("dbo.Tb_Inv_PreInventoryProgram", "PreInventory_ScheduleId_Fk");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Inv_PreInventoryProgram", "PreInventory_ScheduleId_Fk", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "PreInventory_ScheduleId_Fk", "dbo.Tb_Cat_PreInventory_Schedule");
            DropIndex("dbo.Tb_Inv_PreInventoryPorgram_Inventory", new[] { "PreInventory_ScheduleId_Fk" });
            DropColumn("dbo.Tb_Inv_PreInventoryPorgram_Inventory", "PreInventory_ScheduleId_Fk");
            CreateIndex("dbo.Tb_Inv_PreInventoryProgram", "PreInventory_ScheduleId_Fk");
            AddForeignKey("dbo.Tb_Inv_PreInventoryProgram", "PreInventory_ScheduleId_Fk", "dbo.Tb_Cat_PreInventory_Schedule", "Id");
        }
    }
}
