namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_tB_Adjust_alter : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Adj_Adjust", "Inv_InventoryCountId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Adj_Adjust", "Inv_InventoryCountId_Fk");
            AddForeignKey("dbo.Tb_Adj_Adjust", "Inv_InventoryCountId_Fk", "dbo.Tb_Inv_InventoryCount", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Adj_Adjust", "Inv_InventoryCountId_Fk", "dbo.Tb_Inv_InventoryCount");
            DropIndex("dbo.Tb_Adj_Adjust", new[] { "Inv_InventoryCountId_Fk" });
            DropColumn("dbo.Tb_Adj_Adjust", "Inv_InventoryCountId_Fk");
        }
    }
}
