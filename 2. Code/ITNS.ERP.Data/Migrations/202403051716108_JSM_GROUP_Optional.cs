namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_GROUP_Optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Inv_InventoryDifference", new[] { "GroupId_FK" });
            AlterColumn("dbo.Tb_Inv_InventoryDifference", "GroupId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Inv_InventoryDifference", "GroupId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Inv_InventoryDifference", new[] { "GroupId_FK" });
            AlterColumn("dbo.Tb_Inv_InventoryDifference", "GroupId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Inv_InventoryDifference", "GroupId_FK");
        }
    }
}
