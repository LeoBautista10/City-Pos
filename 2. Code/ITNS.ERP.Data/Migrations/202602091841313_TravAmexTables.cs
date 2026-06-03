namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TravAmexTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Trav_Card",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NoAccount = c.String(nullable: false),
                        Name = c.String(nullable: false),
                        Comments = c.String(maxLength: 300),
                        Cat_DepartamentId_FK = c.Int(nullable: false),
                        Admin_UserId_FK = c.Int(nullable: false),
                        Admin_ManagerUserId_FK = c.Int(nullable: false),
                        Cat_AccountId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        TypeDep = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Account", t => t.Cat_AccountId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Department", t => t.Cat_DepartamentId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_ManagerUserId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserId_FK)
                .Index(t => t.Cat_DepartamentId_FK)
                .Index(t => t.Admin_UserId_FK)
                .Index(t => t.Admin_ManagerUserId_FK)
                .Index(t => t.Cat_AccountId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Item",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Status = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        Trav_CardId_FK = c.Int(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        DateBank = c.DateTime(nullable: false),
                        Concept = c.String(maxLength: 1000),
                        Comments = c.String(maxLength: 1000),
                        CommentsManager = c.String(maxLength: 1000),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Trav_Card", t => t.Trav_CardId_FK)
                .Index(t => t.Trav_CardId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Log",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Status = c.Int(nullable: false),
                        Trav_ItemId_FK = c.Int(nullable: false),
                        Admin_UserId_FK = c.Int(nullable: false),
                        Comments = c.String(maxLength: 1000),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Trav_Item", t => t.Trav_ItemId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserId_FK)
                .Index(t => t.Trav_ItemId_FK)
                .Index(t => t.Admin_UserId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Re_Invoice_Item",
                c => new
                    {
                        Trav_ItemId_FK = c.Int(nullable: false),
                        Trav_InvoiceId_FK = c.Int(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                    })
                .PrimaryKey(t => new { t.Trav_ItemId_FK, t.Trav_InvoiceId_FK })
                .ForeignKey("dbo.Tb_Trav_Invoice", t => t.Trav_InvoiceId_FK)
                .ForeignKey("dbo.Tb_Trav_Item", t => t.Trav_ItemId_FK)
                .Index(t => t.Trav_ItemId_FK)
                .Index(t => t.Trav_InvoiceId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Invoice",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Cat_CurrencyId_FK = c.Int(nullable: false),
                        Trav_TypeExpenseId_FK = c.Int(nullable: false),
                        ProviderRFC = c.String(nullable: false),
                        ProviderName = c.String(nullable: false),
                        Subtotal = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 6),
                        InvoiceDate = c.DateTime(nullable: false),
                        TravItemReject = c.Int(nullable: false),
                        TypeRegion = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.Cat_CurrencyId_FK)
                .ForeignKey("dbo.Tb_Trav_TypeExpense", t => t.Trav_TypeExpenseId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CurrencyId_FK)
                .Index(t => t.Trav_TypeExpenseId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Invoice_File",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Trav_InvoiceId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Trav_Invoice", t => t.Trav_InvoiceId_FK)
                .Index(t => t.Trav_InvoiceId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Invoice_Tax",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Trav_InvoiceId_FK = c.Int(nullable: false),
                        Retention = c.Boolean(),
                        IVA = c.Boolean(),
                        Tasa = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TaxCodeSAT = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Trav_Invoice", t => t.Trav_InvoiceId_FK)
                .Index(t => t.Trav_InvoiceId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_TypeExpense",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false),
                        Name = c.String(nullable: false),
                        TypeDep = c.Int(nullable: false),
                        RulesNational = c.Decimal(nullable: false, precision: 18, scale: 6),
                        RulesForeign = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Comments = c.String(maxLength: 300),
                        Cat_AccountId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Account", t => t.Cat_AccountId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_AccountId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Trav_Re_User_Item",
                c => new
                    {
                        Trav_ItemId_FK = c.Int(nullable: false),
                        Admin_UserId_FK = c.Int(nullable: false),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Status = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.Trav_ItemId_FK, t.Admin_UserId_FK })
                .ForeignKey("dbo.Tb_Trav_Item", t => t.Trav_ItemId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserId_FK)
                .Index(t => t.Trav_ItemId_FK)
                .Index(t => t.Admin_UserId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Trav_Card", "Admin_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Trav_Re_User_Item", "Admin_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Trav_Re_User_Item", "Trav_ItemId_FK", "dbo.Tb_Trav_Item");
            DropForeignKey("dbo.Tb_Trav_Re_Invoice_Item", "Trav_ItemId_FK", "dbo.Tb_Trav_Item");
            DropForeignKey("dbo.Tb_Trav_Re_Invoice_Item", "Trav_InvoiceId_FK", "dbo.Tb_Trav_Invoice");
            DropForeignKey("dbo.Tb_Trav_Invoice", "Trav_TypeExpenseId_FK", "dbo.Tb_Trav_TypeExpense");
            DropForeignKey("dbo.Tb_Trav_TypeExpense", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Trav_TypeExpense", "Cat_AccountId_FK", "dbo.Tb_Cat_Account");
            DropForeignKey("dbo.Tb_Trav_Invoice_Tax", "Trav_InvoiceId_FK", "dbo.Tb_Trav_Invoice");
            DropForeignKey("dbo.Tb_Trav_Invoice_File", "Trav_InvoiceId_FK", "dbo.Tb_Trav_Invoice");
            DropForeignKey("dbo.Tb_Trav_Invoice", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_Trav_Invoice", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Trav_Log", "Admin_UserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Trav_Log", "Trav_ItemId_FK", "dbo.Tb_Trav_Item");
            DropForeignKey("dbo.Tb_Trav_Item", "Trav_CardId_FK", "dbo.Tb_Trav_Card");
            DropForeignKey("dbo.Tb_Trav_Card", "Admin_ManagerUserId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Trav_Card", "Cat_DepartamentId_FK", "dbo.Tb_Cat_Department");
            DropForeignKey("dbo.Tb_Trav_Card", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Trav_Card", "Cat_AccountId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Trav_Re_User_Item", new[] { "Admin_UserId_FK" });
            DropIndex("dbo.Tb_Trav_Re_User_Item", new[] { "Trav_ItemId_FK" });
            DropIndex("dbo.Tb_Trav_TypeExpense", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Trav_TypeExpense", new[] { "Cat_AccountId_FK" });
            DropIndex("dbo.Tb_Trav_Invoice_Tax", new[] { "Trav_InvoiceId_FK" });
            DropIndex("dbo.Tb_Trav_Invoice_File", new[] { "Trav_InvoiceId_FK" });
            DropIndex("dbo.Tb_Trav_Invoice", new[] { "Trav_TypeExpenseId_FK" });
            DropIndex("dbo.Tb_Trav_Invoice", new[] { "Cat_CurrencyId_FK" });
            DropIndex("dbo.Tb_Trav_Invoice", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Trav_Re_Invoice_Item", new[] { "Trav_InvoiceId_FK" });
            DropIndex("dbo.Tb_Trav_Re_Invoice_Item", new[] { "Trav_ItemId_FK" });
            DropIndex("dbo.Tb_Trav_Log", new[] { "Admin_UserId_FK" });
            DropIndex("dbo.Tb_Trav_Log", new[] { "Trav_ItemId_FK" });
            DropIndex("dbo.Tb_Trav_Item", new[] { "Trav_CardId_FK" });
            DropIndex("dbo.Tb_Trav_Card", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Trav_Card", new[] { "Cat_AccountId_FK" });
            DropIndex("dbo.Tb_Trav_Card", new[] { "Admin_ManagerUserId_FK" });
            DropIndex("dbo.Tb_Trav_Card", new[] { "Admin_UserId_FK" });
            DropIndex("dbo.Tb_Trav_Card", new[] { "Cat_DepartamentId_FK" });
            DropTable("dbo.Tb_Trav_Re_User_Item");
            DropTable("dbo.Tb_Trav_TypeExpense");
            DropTable("dbo.Tb_Trav_Invoice_Tax");
            DropTable("dbo.Tb_Trav_Invoice_File");
            DropTable("dbo.Tb_Trav_Invoice");
            DropTable("dbo.Tb_Trav_Re_Invoice_Item");
            DropTable("dbo.Tb_Trav_Log");
            DropTable("dbo.Tb_Trav_Item");
            DropTable("dbo.Tb_Trav_Card");
        }
    }
}
