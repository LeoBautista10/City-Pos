namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LabelInfo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Label_Info",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ArticleId_FK = c.Int(nullable: false),
                        CountryProId_FK = c.Int(),
                        CountryAcId_FK = c.Int(),
                        Label_DesingId_FK = c.Int(nullable: false),
                        Den_Distin = c.String(nullable: false),
                        Den_General = c.String(nullable: false),
                        Conteint = c.String(nullable: false),
                        DirecctionProv = c.String(nullable: false),
                        DirecctionAc = c.String(nullable: false),
                        Register = c.String(nullable: false),
                        Import = c.Boolean(nullable: false),
                        Leyend = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_Country", t => t.CountryAcId_FK)
                .ForeignKey("dbo.Tb_Cat_Country", t => t.CountryProId_FK)
                .ForeignKey("dbo.Tb_Cat_Label_Desing", t => t.Label_DesingId_FK)
                .Index(t => t.ArticleId_FK)
                .Index(t => t.CountryProId_FK)
                .Index(t => t.CountryAcId_FK)
                .Index(t => t.Label_DesingId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Label_Desing",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TemplateName = c.String(nullable: false),
                        Description = c.String(maxLength: 120),
                        Body = c.String(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Heigth = c.Int(nullable: false),
                        Width = c.Int(nullable: false),
                        MarginX = c.Int(nullable: false),
                        MarginY = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cat_Label_Icon",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Label_InfoId_FK = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Comment = c.String(maxLength: 120),
                        Url = c.String(nullable: false),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Label_Info", t => t.Label_InfoId_FK)
                .Index(t => t.Label_InfoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Label_Icon", "Label_InfoId_FK", "dbo.Tb_Cat_Label_Info");
            DropForeignKey("dbo.Tb_Cat_Label_Info", "Label_DesingId_FK", "dbo.Tb_Cat_Label_Desing");
            DropForeignKey("dbo.Tb_Cat_Label_Info", "CountryProId_FK", "dbo.Tb_Cat_Country");
            DropForeignKey("dbo.Tb_Cat_Label_Info", "CountryAcId_FK", "dbo.Tb_Cat_Country");
            DropForeignKey("dbo.Tb_Cat_Label_Info", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_Label_Icon", new[] { "Label_InfoId_FK" });
            DropIndex("dbo.Tb_Cat_Label_Info", new[] { "Label_DesingId_FK" });
            DropIndex("dbo.Tb_Cat_Label_Info", new[] { "CountryAcId_FK" });
            DropIndex("dbo.Tb_Cat_Label_Info", new[] { "CountryProId_FK" });
            DropIndex("dbo.Tb_Cat_Label_Info", new[] { "ArticleId_FK" });
            DropTable("dbo.Tb_Cat_Label_Icon");
            DropTable("dbo.Tb_Cat_Label_Desing");
            DropTable("dbo.Tb_Cat_Label_Info");
        }
    }
}
