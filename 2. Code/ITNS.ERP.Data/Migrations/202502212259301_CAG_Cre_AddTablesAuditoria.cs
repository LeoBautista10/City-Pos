namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTablesAuditoria : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_AuditoriaResultados",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaEjecucion = c.DateTime(nullable: false),
                        NombreScript = c.String(nullable: false, maxLength: 200),
                        Resultado = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_AuditoriaScripts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreScript = c.String(nullable: false, maxLength: 200),
                        NombreTabla = c.String(nullable: false, maxLength: 30),
                        TipoScriptAuditoria = c.Int(nullable: false),
                        ScriptSQL = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_AuditoriaScripts");
            DropTable("dbo.Tb_Cre_AuditoriaResultados");
        }
    }
}
