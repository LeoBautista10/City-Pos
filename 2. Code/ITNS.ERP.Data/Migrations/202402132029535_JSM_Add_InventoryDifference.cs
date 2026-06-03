namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_InventoryDifference : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Inv_InventoryDifference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        GroupId_FK = c.Int(nullable: false),
                        SubGroupId_FK = c.Int(),
                        MissingMoney = c.Decimal(precision: 18, scale: 6),
                        SpareMoney = c.Decimal(precision: 18, scale: 6),
                        ToPay = c.Decimal(precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        SubGroup_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.GroupId_FK)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.SubGroupId_FK)
                .ForeignKey("dbo.Tb_Cat_SubGroup", t => t.SubGroup_Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.GroupId_FK)
                .Index(t => t.SubGroupId_FK)
                .Index(t => t.Created_User)
                .Index(t => t.SubGroup_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Inv_InventoryDifference", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Inv_InventoryDifference", "SubGroup_Id", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Inv_InventoryDifference", "SubGroupId_FK", "dbo.Tb_Inv_Inventory");
            DropForeignKey("dbo.Inv_InventoryDifference", "GroupId_FK", "dbo.Tb_Cat_Group");
            DropIndex("dbo.Inv_InventoryDifference", new[] { "SubGroup_Id" });
            DropIndex("dbo.Inv_InventoryDifference", new[] { "Created_User" });
            DropIndex("dbo.Inv_InventoryDifference", new[] { "SubGroupId_FK" });
            DropIndex("dbo.Inv_InventoryDifference", new[] { "GroupId_FK" });
            DropTable("dbo.Inv_InventoryDifference");
        }
    }
}
