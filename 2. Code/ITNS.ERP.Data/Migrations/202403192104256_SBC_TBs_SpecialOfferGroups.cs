namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TBs_SpecialOfferGroups : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Group_SpecialOffer",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IsItAGiftGroup = c.Boolean(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(),
                        Name = c.String(),
                        Description = c.String(),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Group_SpecialOfferItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_Group_SpecialOfferId_FK = c.Int(nullable: false),
                        Cat_ItemId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_Group_SpecialOffer", t => t.Cat_Group_SpecialOfferId_FK)
                .Index(t => t.Cat_Group_SpecialOfferId_FK)
                .Index(t => t.Cat_ItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Group_SpecialOfferItems", "Cat_Group_SpecialOfferId_FK", "dbo.Tb_Cat_Group_SpecialOffer");
            DropForeignKey("dbo.Tb_Cat_Group_SpecialOfferItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_Group_SpecialOffer", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Group_SpecialOfferItems", new[] { "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_Cat_Group_SpecialOfferItems", new[] { "Cat_Group_SpecialOfferId_FK" });
            DropIndex("dbo.Tb_Cat_Group_SpecialOffer", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_Group_SpecialOfferItems");
            DropTable("dbo.Tb_Cat_Group_SpecialOffer");
        }
    }
}
