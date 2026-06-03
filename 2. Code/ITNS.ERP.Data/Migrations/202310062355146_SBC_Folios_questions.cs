namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Folios_questions : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Question", c => c.String(nullable: false, maxLength: 300,defaultValue:"na"));
            AddColumn("dbo.Tb_Sv_Folios_Questions_Answer", "TypeAnswer", c => c.Int(nullable: false,defaultValue:1));
            AlterColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Answer", c => c.String(nullable: false, maxLength: 300,defaultValue:"na"));
            DropColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Questions_String");
            DropColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Level");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Level", c => c.Int());
            AddColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Questions_String", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Answer", c => c.Boolean());
            DropColumn("dbo.Tb_Sv_Folios_Questions_Answer", "TypeAnswer");
            DropColumn("dbo.Tb_Sv_Folios_Questions_Answer", "Question");
        }
    }
}
