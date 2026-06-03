namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CatalogoSATCartaPorte : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_ClaveTipoCarga",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 6),
                        Description = c.String(nullable: false, maxLength: 600),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 6),
                        Description = c.String(nullable: false, maxLength: 600),
                        Clase_Division = c.String(maxLength: 6),
                        PeligroSecundario = c.String(maxLength: 6),
                        TechnicalName = c.String(maxLength: 600),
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
            DropIndex("dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso", new[] { "Code" });
            DropIndex("dbo.Tb_Sys_SAT_CPorte_ClaveTipoCarga", new[] { "Code" });
            DropTable("dbo.Tb_Sys_SAT_CPorte_MaterialPeligroso");
            DropTable("dbo.Tb_Sys_SAT_CPorte_ClaveTipoCarga");
        }
    }
}
