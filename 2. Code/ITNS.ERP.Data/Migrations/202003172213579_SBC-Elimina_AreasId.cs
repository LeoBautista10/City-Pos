namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBCElimina_AreasId : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", "dbo.Tb_Sys_KPIS_Areas");
            DropIndex("dbo.Tb_KPIS_Parameters", new[] { "KPIS_AreasId_FK" });
            AlterColumn("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK");
            AddForeignKey("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", "dbo.Tb_Sys_KPIS_Areas", "Id");
        }
    }
}
