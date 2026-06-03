namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_catalogos_cporte : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Sys_SAT_CPorte_TipoPermisoId_FK = c.Int(nullable: false),
                        Sys_SAT_CPorte_CveTransporte_Id_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_CveTransporte", t => t.Sys_SAT_CPorte_CveTransporte_Id_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", t => t.Sys_SAT_CPorte_TipoPermisoId_FK)
                .Index(t => t.Sys_SAT_CPorte_TipoPermisoId_FK)
                .Index(t => t.Sys_SAT_CPorte_CveTransporte_Id_FK);
            
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_TipoPermiso",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 3),
                        Description = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte", "Sys_SAT_CPorte_TipoPermisoId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoPermiso");
            DropForeignKey("dbo.Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte", "Sys_SAT_CPorte_CveTransporte_Id_FK", "dbo.Tb_Sys_SAT_CPorte_CveTransporte");
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", new[] { "Code" });
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte", new[] { "Sys_SAT_CPorte_CveTransporte_Id_FK" });
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte", new[] { "Sys_SAT_CPorte_TipoPermisoId_FK" });
            DropTable("dbo.Tb_Sys_SAT_CPorte_TipoPermiso");
            DropTable("dbo.Tb_Sys_SAT_CPorte_TipoPermisoClaveTransporte");
        }
    }
}
