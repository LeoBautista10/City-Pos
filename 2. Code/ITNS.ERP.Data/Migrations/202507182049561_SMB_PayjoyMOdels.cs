namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SMB_PayjoyMOdels : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Retail_PayjoyModel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Code = c.String(nullable: false, maxLength: 50),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(nullable: false, maxLength: 300),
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
                "dbo.Tb_Cat_Article_Retail_PayjoyModel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        Cat_Retail_PayjoyModelId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_Retail_PayjoyModel", t => t.Cat_Retail_PayjoyModelId_FK)
                .Index(t => new { t.Cat_ArticleId_FK, t.Cat_Retail_PayjoyModelId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article_Retail_PayjoyModel", "Cat_Retail_PayjoyModelId_FK", "dbo.Tb_Cat_Retail_PayjoyModel");
            DropForeignKey("dbo.Tb_Cat_Article_Retail_PayjoyModel", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cat_Retail_PayjoyModel", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Article_Retail_PayjoyModel", new[] { "Cat_ArticleId_FK", "Cat_Retail_PayjoyModelId_FK" });
            DropIndex("dbo.Tb_Cat_Retail_PayjoyModel", new[] { "Cat_CompanyId_FK", "Code" });
            DropTable("dbo.Tb_Cat_Article_Retail_PayjoyModel");
            DropTable("dbo.Tb_Cat_Retail_PayjoyModel");
        }
    }
}
