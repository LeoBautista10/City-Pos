namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJ_DiscountByModel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Retail_DownPaymentRangesFinancialModels",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_Retail_DownPRangeFinancialId_FK = c.Int(nullable: false),
                        Cat_ModelId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Art_Classification_2", t => t.Cat_ModelId_FK)
                .ForeignKey("dbo.Tb_Cat_Retail_DownPRangeFinancial", t => t.Cat_Retail_DownPRangeFinancialId_FK)
                .Index(t => t.Cat_Retail_DownPRangeFinancialId_FK)
                .Index(t => t.Cat_ModelId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialModels", "Cat_Retail_DownPRangeFinancialId_FK", "dbo.Tb_Cat_Retail_DownPRangeFinancial");
            DropForeignKey("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialModels", "Cat_ModelId_FK", "dbo.Tb_Cat_Art_Classification_2");
            DropIndex("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialModels", new[] { "Cat_ModelId_FK" });
            DropIndex("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialModels", new[] { "Cat_Retail_DownPRangeFinancialId_FK" });
            DropTable("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialModels");
        }
    }
}
