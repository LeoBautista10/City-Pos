namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDR_WarehouseOptional_WhenCreating_User : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Admin_User", new[] { "WHS_WarehouseId_FK" });
            AlterColumn("dbo.Tb_Admin_User", "WHS_WarehouseId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Admin_User", "WHS_WarehouseId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Admin_User", new[] { "WHS_WarehouseId_FK" });
            AlterColumn("dbo.Tb_Admin_User", "WHS_WarehouseId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Admin_User", "WHS_WarehouseId_FK");
        }
    }
}
