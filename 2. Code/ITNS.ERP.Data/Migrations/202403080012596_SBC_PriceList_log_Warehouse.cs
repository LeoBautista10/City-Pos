namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PriceList_log_Warehouse : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_PriceListItemsLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PriceListItemId_FK = c.Int(nullable: false),
                        OldPrice = c.Decimal(nullable: false, precision: 18, scale: 6),
                        NewPrice = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_PriceListItems", t => t.PriceListItemId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.PriceListItemId_FK)
                .Index(t => t.Created_User);
            
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_PriceListId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_PLSpeecialOfferId_FK", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_PriceListId_FK");
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_PLSpeecialOfferId_FK");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_PLSpeecialOfferId_FK", "dbo.Tb_Cat_PriceList", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_PLSpeecialOfferId_FK", "dbo.Tb_Cat_PriceList");
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList");
            DropForeignKey("dbo.Tb_Cat_PriceListItemsLog", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cat_PriceListItemsLog", "PriceListItemId_FK", "dbo.Tb_Cat_PriceListItems");
            DropIndex("dbo.Tb_Cat_PriceListItemsLog", new[] { "Created_User" });
            DropIndex("dbo.Tb_Cat_PriceListItemsLog", new[] { "PriceListItemId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_PLSpeecialOfferId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_PriceListId_FK" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_PLSpeecialOfferId_FK");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_PriceListId_FK");
            DropTable("dbo.Tb_Cat_PriceListItemsLog");
        }
    }
}
