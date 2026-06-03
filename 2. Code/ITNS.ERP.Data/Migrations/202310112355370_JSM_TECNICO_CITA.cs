namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_TECNICO_CITA : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Assigned_Technicians", "AppoimentId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Assigned_Technicians", "AppoimentId_Fk");
            AddForeignKey("dbo.Tb_Sv_Assigned_Technicians", "AppoimentId_Fk", "dbo.Tb_Sv_Appoiment", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Assigned_Technicians", "AppoimentId_Fk", "dbo.Tb_Sv_Appoiment");
            DropIndex("dbo.Tb_Sv_Assigned_Technicians", new[] { "AppoimentId_Fk" });
            DropColumn("dbo.Tb_Sv_Assigned_Technicians", "AppoimentId_Fk");
        }
    }
}
