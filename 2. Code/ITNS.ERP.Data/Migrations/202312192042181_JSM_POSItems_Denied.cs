namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_POSItems_Denied : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_POSItems_Denied",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ItemId_FK = c.Int(),
                        Cat_CustomerId_FK = c.Int(),
                        Code = c.String(),
                        Name = c.String(),
                        Observation = c.String(),
                        Quantity = c.Decimal(precision: 18, scale: 6),
                        Price = c.Decimal(precision: 18, scale: 6),
                        ProductLine = c.String(),
                        Category = c.String(),
                        Cat_BrandId_Fk = c.Int(),
                        Model = c.String(),
                        Description = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_Cat_Brand", t => t.Cat_BrandId_Fk)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Cat_ItemId_FK)
                .Index(t => t.Cat_CustomerId_FK)
                .Index(t => t.Cat_BrandId_Fk)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_POSItems_Denied", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_BrandId_Fk", "dbo.Tb_Cat_Brand");
            DropForeignKey("dbo.Tb_POSItems_Denied", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Created_User" });
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_BrandId_Fk" });
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_CustomerId_FK" });
            DropIndex("dbo.Tb_POSItems_Denied", new[] { "Cat_ItemId_FK" });
            DropTable("dbo.Tb_POSItems_Denied");
        }
    }
}
