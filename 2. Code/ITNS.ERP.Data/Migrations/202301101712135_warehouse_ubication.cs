namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class warehouse_ubication : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_Warehouse_Ubication",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Ubication_X = c.String(nullable: false),
                        Ubication_Y = c.String(nullable: false),
                        Ubication_Z = c.String(nullable: false),
                        Volume = c.Decimal(nullable: false, precision: 18, scale: 2),
                        In_use = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.WHS_WarehouseId_FK);
            
            AddColumn("dbo.Tb_WHS_Warehouse_LotItem", "Warehouse_UbicationId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Ubication", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "DI_Label", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_WHS_Warehouse_LotItem", "Warehouse_UbicationId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse_LotItem", "Warehouse_UbicationId_FK", "dbo.Tb_WHS_Warehouse_Ubication", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse_LotItem", "Warehouse_UbicationId_FK", "dbo.Tb_WHS_Warehouse_Ubication");
            DropForeignKey("dbo.Tb_WHS_Warehouse_Ubication", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_WHS_Warehouse_Ubication", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse_LotItem", new[] { "Warehouse_UbicationId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "DI_Label");
            DropColumn("dbo.Tb_WHS_Warehouse", "Ubication");
            DropColumn("dbo.Tb_WHS_Warehouse_LotItem", "Warehouse_UbicationId_FK");
            DropTable("dbo.Tb_WHS_Warehouse_Ubication");
        }
    }
}
