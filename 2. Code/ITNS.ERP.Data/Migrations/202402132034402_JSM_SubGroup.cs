namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_SubGroup : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Inv_InventoryDifference", new[] { "SubGroupId_FK" });
            DropColumn("dbo.Inv_InventoryDifference", "Inv_InventoryId_FK");
            RenameColumn(table: "dbo.Inv_InventoryDifference", name: "SubGroupId_FK", newName: "__mig_tmp__0");
            RenameColumn(table: "dbo.Inv_InventoryDifference", name: "SubGroup_Id", newName: "SubGroupId_FK");
            RenameColumn(table: "dbo.Inv_InventoryDifference", name: "__mig_tmp__0", newName: "Inv_InventoryId_FK");
            RenameIndex(table: "dbo.Inv_InventoryDifference", name: "IX_SubGroup_Id", newName: "IX_SubGroupId_FK");
            AlterColumn("dbo.Inv_InventoryDifference", "Inv_InventoryId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Inv_InventoryDifference", "Inv_InventoryId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Inv_InventoryDifference", new[] { "Inv_InventoryId_FK" });
            AlterColumn("dbo.Inv_InventoryDifference", "Inv_InventoryId_FK", c => c.Int());
            RenameIndex(table: "dbo.Inv_InventoryDifference", name: "IX_SubGroupId_FK", newName: "IX_SubGroup_Id");
            RenameColumn(table: "dbo.Inv_InventoryDifference", name: "Inv_InventoryId_FK", newName: "__mig_tmp__0");
            RenameColumn(table: "dbo.Inv_InventoryDifference", name: "SubGroupId_FK", newName: "SubGroup_Id");
            RenameColumn(table: "dbo.Inv_InventoryDifference", name: "__mig_tmp__0", newName: "SubGroupId_FK");
            AddColumn("dbo.Inv_InventoryDifference", "Inv_InventoryId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Inv_InventoryDifference", "SubGroupId_FK");
        }
    }
}
