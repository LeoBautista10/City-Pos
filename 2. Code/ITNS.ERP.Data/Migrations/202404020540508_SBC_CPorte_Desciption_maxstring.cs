namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CPorte_Desciption_maxstring : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_DocAduaneros", "Description", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_RegimenAduanero", "Description", c => c.String(nullable: false, maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_RegimenAduanero", "Description", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_DocAduaneros", "Description", c => c.String(nullable: false, maxLength: 120));
        }
    }
}
