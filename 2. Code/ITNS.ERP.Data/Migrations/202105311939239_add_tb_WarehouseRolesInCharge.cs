namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_tb_WarehouseRolesInCharge : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.WarehouseRolesInCharges",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Sys_RoleId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Roles_Id = c.Int(),
                        Warehouse_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_Role", t => t.Roles_Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.Warehouse_Id)
                .Index(t => t.Roles_Id)
                .Index(t => t.Warehouse_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WarehouseRolesInCharges", "Warehouse_Id", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.WarehouseRolesInCharges", "Roles_Id", "dbo.Tb_Admin_Role");
            DropIndex("dbo.WarehouseRolesInCharges", new[] { "Warehouse_Id" });
            DropIndex("dbo.WarehouseRolesInCharges", new[] { "Roles_Id" });
            DropTable("dbo.WarehouseRolesInCharges");
        }
    }
}
