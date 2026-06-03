namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_Arranque_AF : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Assets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Folio = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Cat_DepartmentId_FK = c.Int(nullable: false),
                        Cat_LocationId_FK = c.Int(nullable: false),
                        Cat_AssetClassificationId_FK = c.Int(nullable: false),
                        Admin_UserManagerId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false, maxLength: 120),
                        LabelNumber = c.String(nullable: false, maxLength: 120),
                        SerieNumber = c.String(nullable: false, maxLength: 120),
                        EconomicNumber = c.String(nullable: false, maxLength: 120),
                        Cat_AccountId_FK = c.Int(nullable: false),
                        Comment = c.String(nullable: false),
                        Re_ReceptionItemId_FK = c.Int(),
                        Sys_AssetsStatusId_FK = c.Int(nullable: false),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        PurchaseOrder = c.String(nullable: false, maxLength: 120),
                        Invoice = c.String(nullable: false, maxLength: 120),
                        OriginalValue = c.Decimal(nullable: false, precision: 18, scale: 6),
                        DateAdquire = c.DateTime(nullable: false),
                        Cat_CurrencyId_FK = c.Int(nullable: false),
                        Cat_ProviderId_FK = c.Int(nullable: false),
                        LeavingDate = c.DateTime(nullable: false),
                        StartDepreciationDate = c.DateTime(nullable: false),
                        BookValue = c.Decimal(nullable: false, precision: 18, scale: 6),
                        DevaluationComulative = c.Decimal(nullable: false, precision: 18, scale: 6),
                        MonthUser = c.Int(nullable: false),
                        DepreciationMethod = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Account", t => t.Cat_AccountId_FK)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_AssetClassification", t => t.Cat_AssetClassificationId_FK)
                .ForeignKey("dbo.Tb_Sys_AssetsStatus", t => t.Sys_AssetsStatusId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.Cat_CurrencyId_FK)
                .ForeignKey("dbo.Tb_Cat_Department", t => t.Cat_DepartmentId_FK)
                .ForeignKey("dbo.Tb_Cat_Location", t => t.Cat_LocationId_FK)
                .ForeignKey("dbo.Tb_Cat_Provider", t => t.Cat_ProviderId_FK)
                .ForeignKey("dbo.Tb_RE_ReceptionItem", t => t.Re_ReceptionItemId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Admin_UserManagerId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_DepartmentId_FK)
                .Index(t => t.Cat_LocationId_FK)
                .Index(t => t.Cat_AssetClassificationId_FK)
                .Index(t => t.Admin_UserManagerId_FK)
                .Index(t => t.Cat_AccountId_FK)
                .Index(t => t.Re_ReceptionItemId_FK)
                .Index(t => t.Sys_AssetsStatusId_FK)
                .Index(t => t.Cat_ArticleId_FK)
                .Index(t => t.Cat_CurrencyId_FK)
                .Index(t => t.Cat_ProviderId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_AssetClassification",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            CreateTable(
                "dbo.Tb_AssetDevaluations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AssetsId_FK = c.Int(nullable: false),
                        Year = c.Int(nullable: false),
                        Month = c.Int(nullable: false),
                        Devaluation = c.Decimal(nullable: false, precision: 18, scale: 6),
                        AccumulateDevaluation = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ValueBooks = c.Decimal(nullable: false, precision: 18, scale: 6),
                        DateApplication = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Assets", t => t.AssetsId_FK)
                .Index(t => t.AssetsId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_AssetsStatus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Assets", "Admin_UserManagerId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Assets", "Re_ReceptionItemId_FK", "dbo.Tb_RE_ReceptionItem");
            DropForeignKey("dbo.Tb_Assets", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropForeignKey("dbo.Tb_Assets", "Cat_LocationId_FK", "dbo.Tb_Cat_Location");
            DropForeignKey("dbo.Tb_Assets", "Cat_DepartmentId_FK", "dbo.Tb_Cat_Department");
            DropForeignKey("dbo.Tb_Assets", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_Assets", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Assets", "Sys_AssetsStatusId_FK", "dbo.Tb_Sys_AssetsStatus");
            DropForeignKey("dbo.Tb_AssetDevaluations", "AssetsId_FK", "dbo.Tb_Assets");
            DropForeignKey("dbo.Tb_Assets", "Cat_AssetClassificationId_FK", "dbo.Tb_Cat_AssetClassification");
            DropForeignKey("dbo.Tb_Cat_AssetClassification", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Assets", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Assets", "Cat_AccountId_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_AssetDevaluations", new[] { "AssetsId_FK" });
            DropIndex("dbo.Tb_Cat_AssetClassification", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_ProviderId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_CurrencyId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Sys_AssetsStatusId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Re_ReceptionItemId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_AccountId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Admin_UserManagerId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_AssetClassificationId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_LocationId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_DepartmentId_FK" });
            DropIndex("dbo.Tb_Assets", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Sys_AssetsStatus");
            DropTable("dbo.Tb_AssetDevaluations");
            DropTable("dbo.Tb_Cat_AssetClassification");
            DropTable("dbo.Tb_Assets");
        }
    }
}
