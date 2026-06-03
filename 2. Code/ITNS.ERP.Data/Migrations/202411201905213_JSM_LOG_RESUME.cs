namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_LOG_RESUME : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_InventoryDifferenceLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventoryDifferenceId_Fk = c.Int(nullable: false),
                        OldMissing = c.Decimal(nullable: false, precision: 18, scale: 6),
                        NewMissing = c.Decimal(nullable: false, precision: 18, scale: 6),
                        OldSpare = c.Decimal(nullable: false, precision: 18, scale: 6),
                        NewSpare = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Comments = c.String(nullable: false, maxLength: 350),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Inv_InventoryDifference", t => t.InventoryDifferenceId_Fk)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.InventoryDifferenceId_Fk)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryDifferenceLog", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Inv_InventoryDifferenceLog", "InventoryDifferenceId_Fk", "dbo.Tb_Inv_InventoryDifference");
            DropIndex("dbo.Tb_Inv_InventoryDifferenceLog", new[] { "Created_User" });
            DropIndex("dbo.Tb_Inv_InventoryDifferenceLog", new[] { "InventoryDifferenceId_Fk" });
            DropTable("dbo.Tb_Inv_InventoryDifferenceLog");
        }
    }
}
