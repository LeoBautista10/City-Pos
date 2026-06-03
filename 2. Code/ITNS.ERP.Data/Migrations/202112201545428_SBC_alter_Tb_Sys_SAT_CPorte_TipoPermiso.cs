namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_alter_Tb_Sys_SAT_CPorte_TipoPermiso : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", new[] { "Code" });
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", "Code", c => c.String(nullable: false, maxLength: 10));
            CreateIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", "Code", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", new[] { "Code" });
            AlterColumn("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", "Code", c => c.String(nullable: false, maxLength: 3));
            CreateIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", "Code", unique: true);
        }
    }
}
