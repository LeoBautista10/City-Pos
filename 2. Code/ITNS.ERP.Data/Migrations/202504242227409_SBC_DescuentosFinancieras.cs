namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_DescuentosFinancieras : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Retail_DownPaymentRangesFinancialWHS",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_Retail_DownPRangeFinancialId_FK = c.Int(nullable: false),
                        WHS_WarehouseId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Retail_DownPRangeFinancial", t => t.Cat_Retail_DownPRangeFinancialId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_WarehouseId_FK)
                .Index(t => t.Cat_Retail_DownPRangeFinancialId_FK)
                .Index(t => t.WHS_WarehouseId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Retail_DownPRangeFinancial",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Retail_DownPaymentRangesId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Financial = c.Int(nullable: false),
                        PercentageDiscount = c.Decimal(precision: 18, scale: 2),
                        Coupon = c.Decimal(precision: 18, scale: 2),
                        Active = c.Boolean(nullable: false),
                        Description = c.String(maxLength: 300),
                        DateStart = c.DateTime(),
                        DateEnd = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Retail_DownPaymentRanges", t => t.Retail_DownPaymentRangesId_FK)
                .Index(t => t.Retail_DownPaymentRangesId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Retail_DownPaymentRanges",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Min = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Max = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Min, t.Max }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialWHS", "WHS_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialWHS", "Cat_Retail_DownPRangeFinancialId_FK", "dbo.Tb_Cat_Retail_DownPRangeFinancial");
            DropForeignKey("dbo.Tb_Cat_Retail_DownPRangeFinancial", "Retail_DownPaymentRangesId_FK", "dbo.Tb_Cat_Retail_DownPaymentRanges");
            DropForeignKey("dbo.Tb_Cat_Retail_DownPaymentRanges", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Retail_DownPRangeFinancial", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Retail_DownPaymentRanges", new[] { "Min", "Max" });
            DropIndex("dbo.Tb_Cat_Retail_DownPaymentRanges", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_Retail_DownPRangeFinancial", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_Retail_DownPRangeFinancial", new[] { "Retail_DownPaymentRangesId_FK" });
            DropIndex("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialWHS", new[] { "WHS_WarehouseId_FK" });
            DropIndex("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialWHS", new[] { "Cat_Retail_DownPRangeFinancialId_FK" });
            DropTable("dbo.Tb_Cat_Retail_DownPaymentRanges");
            DropTable("dbo.Tb_Cat_Retail_DownPRangeFinancial");
            DropTable("dbo.Tb_Cat_Retail_DownPaymentRangesFinancialWHS");
        }
    }
}
