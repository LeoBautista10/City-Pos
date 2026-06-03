namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PriceList : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_PriceList",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                       
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        DateStart = c.DateTime(nullable: false),
                        DateEnd = c.DateTime(nullable: false),
                        Version = c.Int(nullable: false),
                        ParentPriceListId_FK = c.Int(),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_PriceList", t => t.ParentPriceListId_FK)
                .Index(t => t.ParentPriceListId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_PriceListItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_PriceListId_FK = c.Int(nullable: false),
                        Cat_ItemId_FK = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_PriceList", t => t.Cat_PriceListId_FK)
                .Index(t => new { t.Cat_ItemId_FK, t.Cat_PriceListId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_PriceListItems", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList");
            DropForeignKey("dbo.Tb_Cat_PriceListItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_PriceList", "ParentPriceListId_FK", "dbo.Tb_Cat_PriceList");
            DropForeignKey("dbo.Tb_Cat_PriceList", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_PriceListItems", new[] { "Cat_ItemId_FK", "Cat_PriceListId_FK" });
            DropIndex("dbo.Tb_Cat_PriceList", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_PriceList", new[] { "ParentPriceListId_FK" });
            DropTable("dbo.Tb_Cat_PriceListItems");
            DropTable("dbo.Tb_Cat_PriceList");
        }
    }
}
