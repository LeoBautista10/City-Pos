namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_PJ_Pagos : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "Cat_FinancialId_FK" });
            CreateTable(
                "dbo.Tb_Cat_RetailCustomerTag_PayRenference",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RetailCustomerTagsId_FK = c.Int(nullable: false),
                        PaymentReference = c.String(nullable: false, maxLength: 120),
                        PaymentExpiration = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_RetailCustomerTags", t => t.RetailCustomerTagsId_FK)
                .Index(t => t.RetailCustomerTagsId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Retail_FinancialKeys",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Financial = c.Int(nullable: false),
                        Credential = c.String(nullable: false, maxLength: 120),
                        CredentialId = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => new { t.Cat_CompanyId_FK, t.Financial, t.Credential }, unique: true);
            
            AddColumn("dbo.Tb_Admin_User", "SalesClerkId", c => c.String());
            AddColumn("dbo.Tb_SA_POSMonthlyPayment", "Cat_RetailCustomerTagId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_POSMonthlyPayment", "Cat_TagPayReferenceId_FK", c => c.Int());
            AddColumn("dbo.Tb_WHS_WarehouseFinancial", "Cat_RetailFinancialKeysId_FK", c => c.Int());
            AlterColumn("dbo.Tb_SA_POSMonthlyPayment", "Tag", c => c.String(maxLength: 24));
            AlterColumn("dbo.Tb_SA_POSMonthlyPayment", "PhoneNumber", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_WHS_WarehouseFinancial", "Cat_FinancialId_FK", c => c.Int());
            AlterColumn("dbo.Tb_WHS_WarehouseFinancial", "Credential", c => c.String());
            CreateIndex("dbo.Tb_SA_POSMonthlyPayment", "Cat_RetailCustomerTagId_FK");
            CreateIndex("dbo.Tb_SA_POSMonthlyPayment", "Cat_TagPayReferenceId_FK");
            CreateIndex("dbo.Tb_WHS_WarehouseFinancial", "Cat_FinancialId_FK");
            CreateIndex("dbo.Tb_WHS_WarehouseFinancial", "Cat_RetailFinancialKeysId_FK");
            AddForeignKey("dbo.Tb_SA_POSMonthlyPayment", "Cat_RetailCustomerTagId_FK", "dbo.Tb_Cat_RetailCustomerTags", "Id");
            AddForeignKey("dbo.Tb_SA_POSMonthlyPayment", "Cat_TagPayReferenceId_FK", "dbo.Tb_Cat_RetailCustomerTag_PayRenference", "Id");
            AddForeignKey("dbo.Tb_WHS_WarehouseFinancial", "Cat_RetailFinancialKeysId_FK", "dbo.Tb_Cat_Retail_FinancialKeys", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_WarehouseFinancial", "Cat_RetailFinancialKeysId_FK", "dbo.Tb_Cat_Retail_FinancialKeys");
            DropForeignKey("dbo.Tb_SA_POSMonthlyPayment", "Cat_TagPayReferenceId_FK", "dbo.Tb_Cat_RetailCustomerTag_PayRenference");
            DropForeignKey("dbo.Tb_SA_POSMonthlyPayment", "Cat_RetailCustomerTagId_FK", "dbo.Tb_Cat_RetailCustomerTags");
            DropForeignKey("dbo.Tb_Cat_RetailCustomerTag_PayRenference", "RetailCustomerTagsId_FK", "dbo.Tb_Cat_RetailCustomerTags");
            DropIndex("dbo.Tb_Cat_Retail_FinancialKeys", new[] { "Cat_CompanyId_FK", "Financial", "Credential" });
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "Cat_RetailFinancialKeysId_FK" });
            DropIndex("dbo.Tb_WHS_WarehouseFinancial", new[] { "Cat_FinancialId_FK" });
            DropIndex("dbo.Tb_SA_POSMonthlyPayment", new[] { "Cat_TagPayReferenceId_FK" });
            DropIndex("dbo.Tb_SA_POSMonthlyPayment", new[] { "Cat_RetailCustomerTagId_FK" });
            DropIndex("dbo.Tb_Cat_RetailCustomerTag_PayRenference", new[] { "RetailCustomerTagsId_FK" });
            AlterColumn("dbo.Tb_WHS_WarehouseFinancial", "Credential", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_WHS_WarehouseFinancial", "Cat_FinancialId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_SA_POSMonthlyPayment", "PhoneNumber", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_SA_POSMonthlyPayment", "Tag", c => c.String(nullable: false, maxLength: 250));
            DropColumn("dbo.Tb_WHS_WarehouseFinancial", "Cat_RetailFinancialKeysId_FK");
            DropColumn("dbo.Tb_SA_POSMonthlyPayment", "Cat_TagPayReferenceId_FK");
            DropColumn("dbo.Tb_SA_POSMonthlyPayment", "Cat_RetailCustomerTagId_FK");
            DropColumn("dbo.Tb_Admin_User", "SalesClerkId");
            DropTable("dbo.Tb_Cat_Retail_FinancialKeys");
            DropTable("dbo.Tb_Cat_RetailCustomerTag_PayRenference");
            CreateIndex("dbo.Tb_WHS_WarehouseFinancial", "Cat_FinancialId_FK");
        }
    }
}
