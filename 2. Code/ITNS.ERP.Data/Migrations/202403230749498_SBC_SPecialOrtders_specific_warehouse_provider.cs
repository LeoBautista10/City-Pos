namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SPecialOrtders_specific_warehouse_provider : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferProviders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferId_FK = c.Int(nullable: false),
                        Cat_ProviderId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .ForeignKey("dbo.Tb_Cat_SpecialOffer", t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_ProviderId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferWarehouses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferId_FK = c.Int(nullable: false),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_SpecialOffer", t => t.Cat_SpecialOfferId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.WHS_WarehouseId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_SpecialOfferProviders", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferWarehouses", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferWarehouses", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferProviders", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropIndex("dbo.Tb_Cat_SpecialOfferWarehouses", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferWarehouses", new[] { "Cat_SpecialOfferId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferProviders", new[] { "Cat_ProviderId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferProviders", new[] { "Cat_SpecialOfferId_FK" });
            DropTable("dbo.Tb_Cat_SpecialOfferWarehouses");
            DropTable("dbo.Tb_Cat_SpecialOfferProviders");
        }
    }
}
