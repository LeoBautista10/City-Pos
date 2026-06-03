namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SpecialOffer_customer : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_SpecialOfferProviders", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferProviders", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer");
            DropIndex("dbo.Tb_Cat_SpecialOfferProviders", new[] { "Cat_SpecialOfferId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferProviders", new[] { "Cat_ProviderId_FK" });
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferCustomers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferId_FK = c.Int(nullable: false),
                        Cat_CustomerId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .ForeignKey("dbo.Tb_Cat_SpecialOffer", t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_CustomerId_FK);
            
            DropTable("dbo.Tb_Cat_SpecialOfferProviders");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferProviders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferId_FK = c.Int(nullable: false),
                        Cat_ProviderId_FK = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            DropForeignKey("dbo.Tb_Cat_SpecialOfferCustomers", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferCustomers", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_Cat_SpecialOfferCustomers", new[] { "Cat_CustomerId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferCustomers", new[] { "Cat_SpecialOfferId_FK" });
            DropTable("dbo.Tb_Cat_SpecialOfferCustomers");
            CreateIndex("dbo.Tb_Cat_SpecialOfferProviders", "Cat_ProviderId_FK");
            CreateIndex("dbo.Tb_Cat_SpecialOfferProviders", "Cat_SpecialOfferId_FK");
            AddForeignKey("dbo.Tb_Cat_SpecialOfferProviders", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer", "Id");
            AddForeignKey("dbo.Tb_Cat_SpecialOfferProviders", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider", "Id");
        }
    }
}
