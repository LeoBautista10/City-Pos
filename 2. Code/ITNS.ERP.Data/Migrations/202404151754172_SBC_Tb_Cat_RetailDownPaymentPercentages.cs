namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Cat_RetailDownPaymentPercentages : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailDownPaymentPercentages",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_GroupId_FK = c.Int(nullable: false),
                        Percentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Days = c.Int(nullable: false),
                        Description = c.String(maxLength: 250),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.Cat_GroupId_FK)
                .Index(t => t.Cat_GroupId_FK, unique: true);
            
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "MaximumAmountPerPayment", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailDownPaymentPercentages", "Cat_GroupId_FK", "dbo.Tb_Cat_Group");
            DropIndex("dbo.Tb_Cat_RetailDownPaymentPercentages", new[] { "Cat_GroupId_FK" });
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "MaximumAmountPerPayment");
            DropTable("dbo.Tb_Cat_RetailDownPaymentPercentages");
        }
    }
}
