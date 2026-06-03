namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Questions_Answer : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Folio_Questions_Answer",
                c => new
                    {
                        FolioId_FK = c.Int(nullable: false),
                        QuestionId_Fk = c.Int(nullable: false),
                        Questions_String = c.String(nullable: false, maxLength: 300),
                        Answer = c.Boolean(),
                        Level = c.Int(),
                    })
                .PrimaryKey(t => new { t.FolioId_FK, t.QuestionId_Fk })
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FolioId_FK)
                .ForeignKey("dbo.Tb_Cat_Questions", t => t.QuestionId_Fk)
                .Index(t => t.FolioId_FK)
                .Index(t => t.QuestionId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folio_Questions_Answer", "QuestionId_Fk", "dbo.Tb_Cat_Questions");
            DropForeignKey("dbo.Tb_Sv_Folio_Questions_Answer", "FolioId_FK", "dbo.Tb_Sv_Folios");
            DropIndex("dbo.Tb_Sv_Folio_Questions_Answer", new[] { "QuestionId_Fk" });
            DropIndex("dbo.Tb_Sv_Folio_Questions_Answer", new[] { "FolioId_FK" });
            DropTable("dbo.Tb_Sv_Folio_Questions_Answer");
        }
    }
}
