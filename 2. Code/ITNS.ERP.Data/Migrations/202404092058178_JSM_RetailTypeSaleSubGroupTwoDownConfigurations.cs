namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_RetailTypeSaleSubGroupTwoDownConfigurations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_RetailTypeSaleSubGroupTwoDown",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailTypeSaleId_FK = c.Int(nullable: false),
                        Cat_ThirdGroupId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.RetailTypeSaleId_FK)
                .ForeignKey("dbo.Tb_Cat_ThirdGroup", t => t.Cat_ThirdGroupId_FK)
                .Index(t => new { t.RetailTypeSaleId_FK, t.Cat_ThirdGroupId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroupTwoDown", "Cat_ThirdGroupId_FK", "dbo.Tb_Cat_ThirdGroup");
            DropForeignKey("dbo.Tb_Cat_RetailTypeSaleSubGroupTwoDown", "RetailTypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropIndex("dbo.Tb_Cat_RetailTypeSaleSubGroupTwoDown", new[] { "RetailTypeSaleId_FK", "Cat_ThirdGroupId_FK" });
            DropTable("dbo.Tb_Cat_RetailTypeSaleSubGroupTwoDown");
        }
    }
}
