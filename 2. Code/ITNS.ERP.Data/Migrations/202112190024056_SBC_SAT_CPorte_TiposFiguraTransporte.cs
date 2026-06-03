namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SAT_CPorte_TiposFiguraTransporte : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 5),
                        Description = c.String(nullable: false, maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_Sys_SAT_CPorte_TiposFigura",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 5),
                        Description = c.String(nullable: false, maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            AddColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "NumeroEjes", c => c.String());
            AddColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "NumeroLlantas", c => c.String());
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sys_SAT_CPorte_TiposFigura", new[] { "Code" });
            DropIndex("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", new[] { "Code" });
            DropColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "NumeroLlantas");
            DropColumn("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", "NumeroEjes");
            DropTable("dbo.Tb_Sys_SAT_CPorte_TiposFigura");
            DropTable("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque");
        }
    }
}
