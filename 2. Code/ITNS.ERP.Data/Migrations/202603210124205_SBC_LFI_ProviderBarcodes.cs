namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_LFI_ProviderBarcodes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_BarCodesFromProviders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 20),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_ItemBarcodes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ItemId_FK = c.Int(nullable: false),
                        Cat_BarcodeFromProviderId = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_BarCodesFromProviders", t => t.Cat_BarcodeFromProviderId)
                .Index(t => t.Cat_ItemId_FK)
                .Index(t => t.Cat_BarcodeFromProviderId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ItemBarcodes", "Cat_BarcodeFromProviderId", "dbo.Tb_Cat_BarCodesFromProviders");
            DropForeignKey("dbo.Tb_Cat_ItemBarcodes", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_BarCodesFromProviders", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_ItemBarcodes", new[] { "Cat_BarcodeFromProviderId" });
            DropIndex("dbo.Tb_Cat_ItemBarcodes", new[] { "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_Cat_BarCodesFromProviders", new[] { "Code" });
            DropIndex("dbo.Tb_Cat_BarCodesFromProviders", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_ItemBarcodes");
            DropTable("dbo.Tb_Cat_BarCodesFromProviders");
        }
    }
}
