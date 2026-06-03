namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBCAdd_FK_Areas_tb_Indicators : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_Indicators", "KPIS_AreasId_FK", c => c.Int(nullable: false, defaultValue: 1));
            CreateIndex("dbo.Tb_Sys_Indicators", "KPIS_AreasId_FK");
            AddForeignKey("dbo.Tb_Sys_Indicators", "KPIS_AreasId_FK", "dbo.Tb_Sys_KPIS_Areas", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sys_Indicators", "KPIS_AreasId_FK", "dbo.Tb_Sys_KPIS_Areas");
            DropIndex("dbo.Tb_Sys_Indicators", new[] { "KPIS_AreasId_FK" });
            DropColumn("dbo.Tb_Sys_Indicators", "KPIS_AreasId_FK");
        }
    }
}
