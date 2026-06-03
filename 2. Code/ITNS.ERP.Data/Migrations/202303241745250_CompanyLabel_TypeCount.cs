namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CompanyLabel_TypeCount : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_CompanyLabel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        ArticleLabel1ES = c.String(maxLength: 300),
                        ArticleLabel2ES = c.String(maxLength: 300),
                        ArticleLabel3ES = c.String(maxLength: 300),
                        ArticleLabel4ES = c.String(maxLength: 300),
                        ArticleLabel5ES = c.String(maxLength: 300),
                        ArticleLabel6ES = c.String(maxLength: 300),
                        ArticleLabel7ES = c.String(maxLength: 300),
                        ArticleLabel1EN = c.String(maxLength: 300),
                        ArticleLabel2EN = c.String(maxLength: 300),
                        ArticleLabel3EN = c.String(maxLength: 300),
                        ArticleLabel4EN = c.String(maxLength: 300),
                        ArticleLabel5EN = c.String(maxLength: 300),
                        ArticleLabel6EN = c.String(maxLength: 300),
                        ArticleLabel7EN = c.String(maxLength: 300),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Sys_TypeCount",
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
            
            AddColumn("dbo.Tb_Cat_Article", "Sys_TypeCount_Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Article", "Sys_TypeCount_Id_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Sys_TypeCount_Id_FK", "dbo.Tb_Sys_TypeCount", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Sys_TypeCount_Id_FK", "dbo.Tb_Sys_TypeCount");
            DropForeignKey("dbo.Tb_Cat_CompanyLabel", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_CompanyLabel", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_Article", new[] { "Sys_TypeCount_Id_FK" });
            DropColumn("dbo.Tb_Cat_Article", "Sys_TypeCount_Id_FK");
            DropTable("dbo.Tb_Sys_TypeCount");
            DropTable("dbo.Tb_Cat_CompanyLabel");
        }
    }
}
