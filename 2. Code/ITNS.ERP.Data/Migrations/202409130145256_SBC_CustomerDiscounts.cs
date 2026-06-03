namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CustomerDiscounts : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CustomerDiscounts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CustomerId_FK = c.Int(nullable: false),
                        Cat_DiscountId_FK = c.Int(nullable: false),
                        Percentage = c.Boolean(nullable: false),
                        Value = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .ForeignKey("dbo.Tb_Cat_Discounts", t => t.Cat_DiscountId_FK)
                .Index(t => new { t.Cat_CustomerId_FK, t.Cat_DiscountId_FK, t.Percentage }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CustomerDiscounts", "Cat_DiscountId_FK", "dbo.Tb_Cat_Discounts");
            DropForeignKey("dbo.Tb_Cat_CustomerDiscounts", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_Cat_CustomerDiscounts", new[] { "Cat_CustomerId_FK", "Cat_DiscountId_FK", "Percentage" });
            DropTable("dbo.Tb_Cat_CustomerDiscounts");
        }
    }
}
