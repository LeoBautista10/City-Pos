namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_rename_folios_question_answer : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Sv_Folio_Questions_Answer", newName: "Tb_Sv_Folios_Questions_Answer");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Sv_Folios_Questions_Answer", newName: "Tb_Sv_Folio_Questions_Answer");
        }
    }
}
