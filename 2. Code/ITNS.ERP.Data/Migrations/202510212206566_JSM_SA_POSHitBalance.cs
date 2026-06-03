namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_SA_POSHitBalance : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POSHitBalance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        TrasanccionDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        PurchaseAmount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio }, unique: true);
            
            CreateTable(
                "dbo.Tb_SA_POSHitBalanceItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSHitBalanceId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 150),
                        Folio_Authorization = c.String(nullable: false, maxLength: 150),
                        TransactionTime = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Sku = c.String(nullable: false),
                        Status = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_POSHitBalance", t => t.SA_POSHitBalanceId_FK)
                .Index(t => t.SA_POSHitBalanceId_FK)
                .Index(t => new { t.Code, t.Folio_Authorization });
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSHitBalanceItems", "SA_POSHitBalanceId_FK", "dbo.Tb_SA_POSHitBalance");
            DropForeignKey("dbo.Tb_SA_POSHitBalance", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_SA_POSHitBalanceItems", new[] { "Code", "Folio_Authorization" });
            DropIndex("dbo.Tb_SA_POSHitBalanceItems", new[] { "SA_POSHitBalanceId_FK" });
            DropIndex("dbo.Tb_SA_POSHitBalance", new[] { "Cat_CompanyId_FK", "Folio" });
            DropTable("dbo.Tb_SA_POSHitBalanceItems");
            DropTable("dbo.Tb_SA_POSHitBalance");
        }
    }
}
