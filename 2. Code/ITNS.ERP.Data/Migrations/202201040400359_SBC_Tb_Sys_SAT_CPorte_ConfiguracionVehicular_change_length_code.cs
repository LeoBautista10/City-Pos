namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Sys_SAT_CPorte_ConfiguracionVehicular_change_length_code : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", new[] { "Code" });
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "Code", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "Description", c => c.String(nullable: false, maxLength: 500));
            CreateIndex("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "Code", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", new[] { "Code" });
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "Description", c => c.String(nullable: false, maxLength: 250));
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "Code", c => c.String(nullable: false, maxLength: 5));
            CreateIndex("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "Code", unique: true);
        }
    }
}
