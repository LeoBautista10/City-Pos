namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_InvetarioAuditores : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_InventoryAuditors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventoryId_FK = c.Int(nullable: false),
                        UserAuditorId_FK = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.InventoryId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.UserAuditorId_FK)
                .Index(t => new { t.InventoryId_FK, t.UserAuditorId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryAuditors", "UserAuditorId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Inv_InventoryAuditors", "InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropIndex("dbo.Tb_Inv_InventoryAuditors", new[] { "InventoryId_FK", "UserAuditorId_FK" });
            DropTable("dbo.Tb_Inv_InventoryAuditors");
        }
    }
}
