namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_BranchTypeSales : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_BranchTypeSales",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Whs_BranchId_FK = c.Int(nullable: false),
                        Cat_Retail_TypeSaleId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailTypeSale", t => t.Cat_Retail_TypeSaleId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.Whs_BranchId_FK)
                .Index(t => new { t.Whs_BranchId_FK, t.Cat_Retail_TypeSaleId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_BranchTypeSales", "Whs_BranchId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cat_BranchTypeSales", "Cat_Retail_TypeSaleId_FK", "dbo.Tb_Cat_RetailTypeSale");
            DropIndex("dbo.Tb_Cat_BranchTypeSales", new[] { "Whs_BranchId_FK", "Cat_Retail_TypeSaleId_FK" });
            DropTable("dbo.Tb_Cat_BranchTypeSales");
        }
    }
}
