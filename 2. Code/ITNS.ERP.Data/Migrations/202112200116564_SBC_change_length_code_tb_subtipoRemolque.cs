namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_change_length_code_tb_subtipoRemolque : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", new[] { "Code" });
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", "Code", c => c.String(nullable: false, maxLength: 10));
            CreateIndex("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", "Code", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", new[] { "Code" });
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", "Code", c => c.String(nullable: false, maxLength: 5));
            CreateIndex("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", "Code", unique: true);
        }
    }
}
