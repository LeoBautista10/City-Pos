namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_GroupsToAudit : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Inv_InventoryGroupsAudit",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Inv_InventoryId_FK = c.Int(nullable: false),
                        Cat_GroupId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.Cat_GroupId_FK)
                .ForeignKey("dbo.Tb_Inv_Inventory", t => t.Inv_InventoryId_FK)
                .Index(t => t.Inv_InventoryId_FK)
                .Index(t => t.Cat_GroupId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryGroupsAudit", "Inv_InventoryId_FK", "dbo.Tb_Inv_Inventory");
            DropForeignKey("dbo.Tb_Inv_InventoryGroupsAudit", "Cat_GroupId_FK", "dbo.Tb_Cat_Group");
            DropIndex("dbo.Tb_Inv_InventoryGroupsAudit", new[] { "Cat_GroupId_FK" });
            DropIndex("dbo.Tb_Inv_InventoryGroupsAudit", new[] { "Inv_InventoryId_FK" });
            DropTable("dbo.Tb_Inv_InventoryGroupsAudit");
        }
    }
}
