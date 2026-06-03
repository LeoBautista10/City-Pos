namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SpecialOfferItemsGift : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupGiftId_Fk", "dbo.Tb_Cat_Group_SpecialOffer");
            DropIndex("dbo.Tb_Cat_SpecialOfferItems", new[] { "Cat_GroupGiftId_Fk" });
            CreateTable(
                "dbo.Tb_Cat_SpecialOfferItemsGift",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_SpecialOfferItemsId_FK = c.Int(nullable: false),
                        Cat_GroupGiftId_Fk = c.Int(nullable: false),
                        Gift_Quantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group_SpecialOffer", t => t.Cat_GroupGiftId_Fk)
                .ForeignKey("dbo.Tb_Cat_SpecialOfferItems", t => t.Cat_SpecialOfferItemsId_FK)
                .Index(t => t.Cat_SpecialOfferItemsId_FK)
                .Index(t => t.Cat_GroupGiftId_Fk);
            
            DropColumn("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupGiftId_Fk");
            DropColumn("dbo.Tb_Cat_SpecialOfferItems", "Gift_Quantity");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_SpecialOfferItems", "Gift_Quantity", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupGiftId_Fk", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_Cat_SpecialOfferItemsGift", "Cat_SpecialOfferItemsId_FK", "dbo.Tb_Cat_SpecialOfferItems");
            DropForeignKey("dbo.Tb_Cat_SpecialOfferItemsGift", "Cat_GroupGiftId_Fk", "dbo.Tb_Cat_Group_SpecialOffer");
            DropIndex("dbo.Tb_Cat_SpecialOfferItemsGift", new[] { "Cat_GroupGiftId_Fk" });
            DropIndex("dbo.Tb_Cat_SpecialOfferItemsGift", new[] { "Cat_SpecialOfferItemsId_FK" });
            DropTable("dbo.Tb_Cat_SpecialOfferItemsGift");
            CreateIndex("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupGiftId_Fk");
            AddForeignKey("dbo.Tb_Cat_SpecialOfferItems", "Cat_GroupGiftId_Fk", "dbo.Tb_Cat_Group_SpecialOffer", "Id");
        }
    }
}
