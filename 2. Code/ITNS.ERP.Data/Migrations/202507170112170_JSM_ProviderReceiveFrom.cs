namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ProviderReceiveFrom : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ProviderReciveFrom",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ProviderId_FK = c.Int(nullable: false),
                        Cat_CityId_FK = c.Int(nullable: false),
                        Street = c.String(nullable: false, maxLength: 120),
                        OutdoorNumber = c.String(nullable: false, maxLength: 10),
                        InteriorNumber = c.String(maxLength: 10),
                        ReferenceStreet = c.String(maxLength: 300),
                        Colony = c.String(nullable: false, maxLength: 120),
                        PostalCode = c.String(nullable: false, maxLength: 10),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.Cat_CityId_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .Index(t => t.Cat_ProviderId_FK)
                .Index(t => t.Cat_CityId_FK);
            
            AddColumn("dbo.Tb_Cat_Provider", "ReciveFrom", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_ProviderReciveFromId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_ProviderReciveFromId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_ProviderReciveFromId_FK", "dbo.Tb_Cat_ProviderReciveFrom", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_ProviderReciveFromId_FK", "dbo.Tb_Cat_ProviderReciveFrom");
            DropForeignKey("dbo.Tb_Cat_ProviderReciveFrom", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_Cat_ProviderReciveFrom", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_ProviderReciveFrom", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_Cat_ProviderReciveFrom", new[] { "Cat_ProviderId_FK" });
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_ProviderReciveFromId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_ProviderReciveFromId_FK");
            DropColumn("dbo.Tb_Cat_Provider", "ReciveFrom");
            DropTable("dbo.Tb_Cat_ProviderReciveFrom");
        }
    }
}
