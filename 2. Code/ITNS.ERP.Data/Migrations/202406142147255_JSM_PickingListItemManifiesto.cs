namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PickingListItemManifiesto : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PiL_PickingListItemManifesto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CatArticle_ItemId_FK = c.Int(nullable: false),
                        Pil_PickingListItemId_FK = c.Int(nullable: false),
                        NumberPallet = c.Int(nullable: false),
                        NumberBox = c.Int(nullable: false),
                        GrossWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        NetWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PalletWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        BoxAverangeWeight = c.Decimal(nullable: false, precision: 18, scale: 6),
                        NumberTravel = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.CatArticle_ItemId_FK)
                .ForeignKey("dbo.Tb_PiL_PickingListItem", t => t.Pil_PickingListItemId_FK)
                .Index(t => t.CatArticle_ItemId_FK)
                .Index(t => t.Pil_PickingListItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingListItemManifesto", "Pil_PickingListItemId_FK", "dbo.Tb_PiL_PickingListItem");
            DropForeignKey("dbo.Tb_PiL_PickingListItemManifesto", "CatArticle_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_PiL_PickingListItemManifesto", new[] { "Pil_PickingListItemId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListItemManifesto", new[] { "CatArticle_ItemId_FK" });
            DropTable("dbo.Tb_PiL_PickingListItemManifesto");
        }
    }
}
