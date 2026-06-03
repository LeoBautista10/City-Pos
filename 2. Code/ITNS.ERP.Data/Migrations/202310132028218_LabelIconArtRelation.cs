namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LabelIconArtRelation : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_Label_Icon", "Label_InfoId_FK", "dbo.Tb_Cat_Label_Info");
            DropIndex("dbo.Tb_Cat_Label_Icon", new[] { "Label_InfoId_FK" });
            CreateTable(
                "dbo.Tb_Cat_Label_ArtIcon",
                c => new
                    {
                        Cat_ArticleId_FK = c.Int(nullable: false),
                        Cat_Label_IconId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => new { t.Cat_ArticleId_FK, t.Cat_Label_IconId_FK })
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ArticleId_FK)
                .ForeignKey("dbo.Tb_Cat_Label_Icon", t => t.Cat_Label_IconId_FK)
                .Index(t => t.Cat_ArticleId_FK)
                .Index(t => t.Cat_Label_IconId_FK);
            
            DropColumn("dbo.Tb_Cat_Label_Icon", "Label_InfoId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Label_Icon", "Label_InfoId_FK", c => c.Int(nullable: false));
            DropForeignKey("dbo.Tb_Cat_Label_ArtIcon", "Cat_Label_IconId_FK", "dbo.Tb_Cat_Label_Icon");
            DropForeignKey("dbo.Tb_Cat_Label_ArtIcon", "Cat_ArticleId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_Cat_Label_ArtIcon", new[] { "Cat_Label_IconId_FK" });
            DropIndex("dbo.Tb_Cat_Label_ArtIcon", new[] { "Cat_ArticleId_FK" });
            DropTable("dbo.Tb_Cat_Label_ArtIcon");
            CreateIndex("dbo.Tb_Cat_Label_Icon", "Label_InfoId_FK");
            AddForeignKey("dbo.Tb_Cat_Label_Icon", "Label_InfoId_FK", "dbo.Tb_Cat_Label_Info", "Id");
        }
    }
}
