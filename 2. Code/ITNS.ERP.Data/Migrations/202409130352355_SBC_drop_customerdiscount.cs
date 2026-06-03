namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_drop_customerdiscount : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_CustomerDiscounts", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_Cat_CustomerDiscounts", "Cat_DiscountId_FK", "dbo.Tb_Cat_Discounts");
            DropIndex("dbo.Tb_Cat_CustomerDiscounts", new[] { "Cat_CustomerId_FK", "Cat_DiscountId_FK", "Percentage" });
            DropTable("dbo.Tb_Cat_CustomerDiscounts");
        }
        
        public override void Down()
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
                .PrimaryKey(t => t.Id);
            
            CreateIndex("dbo.Tb_Cat_CustomerDiscounts", new[] { "Cat_CustomerId_FK", "Cat_DiscountId_FK", "Percentage" }, unique: true);
            AddForeignKey("dbo.Tb_Cat_CustomerDiscounts", "Cat_DiscountId_FK", "dbo.Tb_Cat_Discounts", "Id");
            AddForeignKey("dbo.Tb_Cat_CustomerDiscounts", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer", "Id");
        }
    }
}
