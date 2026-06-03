namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SpecialOffers : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferId_FK = c.Int(nullable: false),
                        Cat_GroupSpecialOfferId_FK = c.Int(nullable: false),
                        SpecialOffer_Quantity = c.Int(nullable: false),
                        Cat_GroupGiftId_Fk = c.Int(nullable: false),
                        Gift_Quantity = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group_SpecialOffer", t => t.Cat_GroupSpecialOfferId_FK)
                .ForeignKey("dbo.Tb_Cat_Group_SpecialOffer", t => t.Cat_GroupGiftId_Fk)
                .ForeignKey("dbo.Tb_Cat_SpecialOffer", t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_GroupSpecialOfferId_FK)
                .Index(t => t.Cat_GroupGiftId_Fk);
            
            CreateTable(
                "dbo.Tb_Cat_SpecialOffer",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        DateStart = c.DateTime(nullable: false),
                        DateEnd = c.DateTime(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferDays",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferId_FK = c.Int(nullable: false),
                        Day = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_SpecialOffer", t => t.Cat_SpecialOfferId_FK)
                .Index(t => t.Cat_SpecialOfferId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_SpecialOfferItems", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferDays", "Cat_SpecialOfferId_FK", "dbo.Tb_Cat_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupGiftId_Fk", "dbo.Tb_Cat_Group_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupSpecialOfferId_FK", "dbo.Tb_Cat_Group_SpecialOffer");
            DropIndex("dbo.Tb_Cat_SpecialOfferDays", new[] { "Cat_SpecialOfferId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferItems", new[] { "Cat_GroupGiftId_Fk" });
            DropIndex("dbo.Tb_Cat_SpecialOfferItems", new[] { "Cat_GroupSpecialOfferId_FK" });
            DropIndex("dbo.Tb_Cat_SpecialOfferItems", new[] { "Cat_SpecialOfferId_FK" });
            DropTable("dbo.Tb_Cat_SpecialOfferDays");
            DropTable("dbo.Tb_Cat_SpecialOffer");
            DropTable("dbo.Tb_Cat_SpecialOfferItems");
        }
    }
}
