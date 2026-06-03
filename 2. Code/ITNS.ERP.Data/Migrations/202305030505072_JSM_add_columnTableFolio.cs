namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_columnTableFolio : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Estatus_Id" });
            DropColumn("dbo.Tb_Sv_Folios", "EstatusId_Fk");
            RenameColumn(table: "dbo.Tb_Sv_Folios", name: "Estatus_Id", newName: "EstatusId_Fk");
            AlterColumn("dbo.Tb_Sv_Folios", "EstatusId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "EstatusId_Fk");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sv_Folios", new[] { "EstatusId_Fk" });
            AlterColumn("dbo.Tb_Sv_Folios", "EstatusId_Fk", c => c.Int(nullable: false));
            RenameColumn(table: "dbo.Tb_Sv_Folios", name: "EstatusId_Fk", newName: "Estatus_Id");
            AddColumn("dbo.Tb_Sv_Folios", "EstatusId_Fk", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Folios", "Estatus_Id");
        }
    }
}
