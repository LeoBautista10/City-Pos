namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Extra_Field : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_ArticleExtraField",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_ExtraFieldId_FK = c.Int(nullable: false),
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        Value = c.String(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_ExtraField", t => t.Cat_ExtraFieldId_FK)
                .Index(t => t.Cat_ExtraFieldId_FK)
                .Index(t => t.Cat_ArticleId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_ExtraField",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 120),
                        Name_MX = c.String(nullable: false, maxLength: 120),
                        Name_US = c.String(nullable: false, maxLength: 120),
                        Catalog_Code = c.String(),
                        Requerid = c.Boolean(nullable: false),
                        Filter = c.Boolean(nullable: false),
                        Active = c.Boolean(nullable: false),
                        DefaultValue = c.String(),
                        Sys_TypeFieldId_FK = c.Int(nullable: false),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Sys_TypeField", t => t.Sys_TypeFieldId_FK)
                .Index(t => t.Sys_TypeFieldId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_TypeField",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        Code = c.String(),
                        Name = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ArticleExtraField", "Cat_ExtraFieldId_FK", "dbo.Tb_Cat_ExtraField");
            DropForeignKey("dbo.Tb_Cat_ExtraField", "Sys_TypeFieldId_FK", "dbo.Tb_Sys_TypeField");
            DropForeignKey("dbo.Tb_Cat_ExtraField", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_ArticleExtraField", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_ExtraField", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_ExtraField", new[] { "Sys_TypeFieldId_FK" });
            DropIndex("dbo.Tb_Cat_ArticleExtraField", new[] { "Cat_ArticleId_FK" });
            DropIndex("dbo.Tb_Cat_ArticleExtraField", new[] { "Cat_ExtraFieldId_FK" });
            DropTable("dbo.Tb_Sys_TypeField");
            DropTable("dbo.Tb_Cat_ExtraField");
            DropTable("dbo.Tb_Cat_ArticleExtraField");
        }
    }
}
