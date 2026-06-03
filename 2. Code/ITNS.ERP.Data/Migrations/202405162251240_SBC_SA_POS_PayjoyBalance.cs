namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SA_POS_PayjoyBalance : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSPayJoyBalance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        TrasanccionDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio });
            
            CreateTable(
                "dbo.Tb_SA_POSPayJoyBalanceItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSPayJoyBalanceId_FK = c.Int(nullable: false),
                        TransactionTime = c.DateTime(nullable: false),
                        MerchantName = c.String(nullable: false, maxLength: 50),
                        Device = c.String(nullable: false, maxLength: 10),
                        TransactionType = c.String(nullable: false, maxLength: 30),
                        DeviceFamily = c.String(nullable: false, maxLength: 50),
                        DeviceModel = c.String(nullable: false, maxLength: 50),
                        Imei = c.String(nullable: false, maxLength: 20),
                        SalesClerkId = c.String(nullable: false, maxLength: 10),
                        SalesClerkName = c.String(nullable: false, maxLength: 100),
                        Months = c.Int(nullable: false),
                        FinanceProduct = c.String(nullable: false, maxLength: 30),
                        OwedByPayJoy = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OwedByCitycellMX = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_POSPayJoyBalance", t => t.SA_POSPayJoyBalanceId_FK)
                .Index(t => t.SA_POSPayJoyBalanceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalanceItems", "SA_POSPayJoyBalanceId_FK", "dbo.Tb_SA_POSPayJoyBalance");
            DropForeignKey("dbo.Tb_SA_POSPayJoyBalance", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "SA_POSPayJoyBalanceId_FK" });
            DropIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "Cat_CompanyId_FK", "Folio" });
            DropTable("dbo.Tb_SA_POSPayJoyBalanceItems");
            DropTable("dbo.Tb_SA_POSPayJoyBalance");
        }
    }
}
