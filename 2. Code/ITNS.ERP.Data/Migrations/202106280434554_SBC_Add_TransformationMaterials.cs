
namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_TransformationMaterials : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_TransformationMaterialItemLot",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TransformationMaterialItemId_FK = c.Int(nullable: false),
                        WHS_WarehouseLotItemId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_TransformationMaterialItem", t => t.TransformationMaterialItemId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse_LotItem", t => t.WHS_WarehouseLotItemId_FK)
                .Index(t => t.TransformationMaterialItemId_FK)
                .Index(t => t.WHS_WarehouseLotItemId_FK);
            
            CreateTable(
                "dbo.Tb_TransformationMaterialItem",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TransformationMaterialId_FK = c.Int(nullable: false),
                        ArticleId_FK = c.Int(nullable: false),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 6),
                        UnitOfMeasurementId_FK = c.Int(nullable: false),
                        Comments = c.String(maxLength: 300),
                        ItIsMaterialRaw = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_FK)
                .ForeignKey("dbo.Tb_TransformationMaterial", t => t.TransformationMaterialId_FK)
                .ForeignKey("dbo.Tb_Cat_UnitOfMeasure", t => t.UnitOfMeasurementId_FK)
                .Index(t => t.TransformationMaterialId_FK)
                .Index(t => t.ArticleId_FK)
                .Index(t => t.UnitOfMeasurementId_FK);
            
            CreateTable(
                "dbo.Tb_TransformationMaterial",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        WarehouseId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Comments = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WarehouseId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio }, unique: true)
                .Index(t => t.WarehouseId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TransformationMaterialItemLot", "WHS_WarehouseLotItemId_FK", "dbo.Tb_WHS_Warehouse_LotItem");
            DropForeignKey("dbo.Tb_TransformationMaterialItemLot", "TransformationMaterialItemId_FK", "dbo.Tb_TransformationMaterialItem");
            DropForeignKey("dbo.Tb_TransformationMaterialItem", "UnitOfMeasurementId_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropForeignKey("dbo.Tb_TransformationMaterialItem", "TransformationMaterialId_FK", "dbo.Tb_TransformationMaterial");
            DropForeignKey("dbo.Tb_TransformationMaterial", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_TransformationMaterial", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_TransformationMaterial", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_TransformationMaterialItem", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_TransformationMaterial", new[] { "Created_User" });
            DropIndex("dbo.Tb_TransformationMaterial", new[] { "WarehouseId_FK" });
            DropIndex("dbo.Tb_TransformationMaterial", new[] { "Cat_CompanyId_FK", "Folio" });
            DropIndex("dbo.Tb_TransformationMaterialItem", new[] { "UnitOfMeasurementId_FK" });
            DropIndex("dbo.Tb_TransformationMaterialItem", new[] { "ArticleId_FK" });
            DropIndex("dbo.Tb_TransformationMaterialItem", new[] { "TransformationMaterialId_FK" });
            DropIndex("dbo.Tb_TransformationMaterialItemLot", new[] { "WHS_WarehouseLotItemId_FK" });
            DropIndex("dbo.Tb_TransformationMaterialItemLot", new[] { "TransformationMaterialItemId_FK" });
            DropTable("dbo.Tb_TransformationMaterial");
            DropTable("dbo.Tb_TransformationMaterialItem");
            DropTable("dbo.Tb_TransformationMaterialItemLot");
        }
    }
}
