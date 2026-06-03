namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_InventorySellers : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_InventorySellers",
                c => new
                    {
                        InventoryId_Fk = c.Int(nullable: false),
                        UserId_Fk = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.InventoryId_Fk, t.UserId_Fk })
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.InventoryId_Fk)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserId_Fk)
                .Index(t => t.InventoryId_Fk)
                .Index(t => t.UserId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventorySellers", "UserId_Fk", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Inv_InventorySellers", "InventoryId_Fk", "dbo.Tb_Inv_Inventory");
            DropIndex("dbo.Tb_Inv_InventorySellers", new[] { "UserId_Fk" });
            DropIndex("dbo.Tb_Inv_InventorySellers", new[] { "InventoryId_Fk" });
            DropTable("dbo.Tb_Inv_InventorySellers");
        }
    }
}
