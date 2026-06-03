namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CartaPorte_cat : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_DocAduaneros",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 3),
                        Description = c.String(nullable: false, maxLength: 120),
                        InitDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_RegimenAduanero",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 3),
                        Description = c.String(nullable: false, maxLength: 120),
                        Import = c.Boolean(nullable: false),
                        Export = c.Boolean(nullable: false),
                        InitDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_TipoMateria",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 3),
                        Description = c.String(nullable: false, maxLength: 120),
                        InitDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(),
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
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TipoMateria", new[] { "Code" });
            DropIndex("dbo.Tb_Sys_SAT_CPorte_RegimenAduanero", new[] { "Code" });
            DropIndex("dbo.Tb_Sys_SAT_CPorte_DocAduaneros", new[] { "Code" });
            DropTable("dbo.Tb_Sys_SAT_CPorte_TipoMateria");
            DropTable("dbo.Tb_Sys_SAT_CPorte_RegimenAduanero");
            DropTable("dbo.Tb_Sys_SAT_CPorte_DocAduaneros");
        }
    }
}
