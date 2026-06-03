namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_SaleManifiestoDiscount : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_Sale_ManifiestoDiscount",
                c => new
                    {
                        SA_SaleId_FK = c.Int(nullable: false),
                        TotalAmountDiscount = c.Decimal(precision: 18, scale: 2),
                        TotalAmountPersentage = c.Decimal(precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.SA_SaleId_FK)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SA_SaleId_FK)
                .Index(t => t.SA_SaleId_FK);
            
            CreateTable(
                "dbo.Tb_SA_Sale_ManifiestoDiscountItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_ManifiestoDiscountId_FK = c.Int(nullable: false),
                        Cat_DiscountId_FK = c.Int(nullable: false),
                        Percentage = c.Boolean(nullable: false),
                        Value = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Discounts", t => t.Cat_DiscountId_FK)
                .ForeignKey("dbo.Tb_SA_Sale_ManifiestoDiscount", t => t.SA_ManifiestoDiscountId_FK)
                .Index(t => t.SA_ManifiestoDiscountId_FK)
                .Index(t => t.Cat_DiscountId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_Sale_ManifiestoDiscount", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropForeignKey("dbo.Tb_SA_Sale_ManifiestoDiscountItems", "SA_ManifiestoDiscountId_FK", "dbo.Tb_SA_Sale_ManifiestoDiscount");
            DropForeignKey("dbo.Tb_SA_Sale_ManifiestoDiscountItems", "Cat_DiscountId_FK", "dbo.Tb_Cat_Discounts");
            DropIndex("dbo.Tb_SA_Sale_ManifiestoDiscountItems", new[] { "Cat_DiscountId_FK" });
            DropIndex("dbo.Tb_SA_Sale_ManifiestoDiscountItems", new[] { "SA_ManifiestoDiscountId_FK" });
            DropIndex("dbo.Tb_SA_Sale_ManifiestoDiscount", new[] { "SA_SaleId_FK" });
            DropTable("dbo.Tb_SA_Sale_ManifiestoDiscountItems");
            DropTable("dbo.Tb_SA_Sale_ManifiestoDiscount");
        }
    }
}
