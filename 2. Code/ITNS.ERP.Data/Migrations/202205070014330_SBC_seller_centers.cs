namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_seller_centers : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_SellerCenters",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Url = c.String(nullable: false),
                        PublicKey = c.String(nullable: false),
                        PrivateKey = c.String(nullable: false),
                        CustomerId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.CustomerId_FK)
                .Index(t => t.CustomerId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_ArticleSellerCenter",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SKU = c.String(maxLength: 250),
                        ArticleId_Fk = c.Int(nullable: false),
                        SellerCenterId_FK = c.Int(nullable: false),
                        Description = c.String(maxLength: 500),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_Fk)
                .ForeignKey("dbo.Tb_Cat_SellerCenters", t => t.SellerCenterId_FK)
                .Index(t => t.ArticleId_Fk)
                .Index(t => t.SellerCenterId_FK);
            
            AddColumn("dbo.Tb_Cat_Article", "UPC", c => c.String(maxLength: 256));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_SellerCenters", "CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_Cat_SellerCenters", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_ArticleSellerCenter", "SellerCenterId_FK", "dbo.Tb_Cat_SellerCenters");
            DropForeignKey("dbo.Tb_Cat_ArticleSellerCenter", "ArticleId_Fk", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_ArticleSellerCenter", new[] { "SellerCenterId_FK" });
            DropIndex("dbo.Tb_Cat_ArticleSellerCenter", new[] { "ArticleId_Fk" });
            DropIndex("dbo.Tb_Cat_SellerCenters", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_SellerCenters", new[] { "CustomerId_FK" });
            DropColumn("dbo.Tb_Cat_Article", "UPC");
            DropTable("dbo.Tb_Cat_ArticleSellerCenter");
            DropTable("dbo.Tb_Cat_SellerCenters");
        }
    }
}
