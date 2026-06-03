namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CustomerDiscountCOnfig : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CustomerDiscount",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Cat_CustomerId_FK = c.Int(nullable: false),
                        Active = c.Boolean(nullable: false),
                        ApplyTo = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Customer", t => t.Cat_CustomerId_FK)
                .Index(t => new { t.Cat_CustomerId_FK, t.ApplyTo }, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_CustomerDiscountItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CustomerDiscountId_FK = c.Int(nullable: false),
                        Cat_DiscountId_FK = c.Int(nullable: false),
                        Percentage = c.Boolean(nullable: false),
                        Value = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_CustomerDiscount", t => t.Cat_CustomerDiscountId_FK)
                .ForeignKey("dbo.Tb_Cat_Discounts", t => t.Cat_DiscountId_FK)
                .Index(t => new { t.Cat_DiscountId_FK, t.Cat_CustomerDiscountId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_CustomerDiscountItems", "Cat_DiscountId_FK", "dbo.Tb_Cat_Discounts");
            DropForeignKey("dbo.Tb_Cat_CustomerDiscountItems", "Cat_CustomerDiscountId_FK", "dbo.Tb_Cat_CustomerDiscount");
            DropForeignKey("dbo.Tb_Cat_CustomerDiscount", "Cat_CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_Cat_CustomerDiscountItems", new[] { "Cat_DiscountId_FK", "Cat_CustomerDiscountId_FK" });
            DropIndex("dbo.Tb_Cat_CustomerDiscount", new[] { "Cat_CustomerId_FK", "ApplyTo" });
            DropTable("dbo.Tb_Cat_CustomerDiscountItems");
            DropTable("dbo.Tb_Cat_CustomerDiscount");
        }
    }
}
