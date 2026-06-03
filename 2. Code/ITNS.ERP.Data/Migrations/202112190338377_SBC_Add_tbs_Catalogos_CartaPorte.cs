namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_tbs_Catalogos_CartaPorte : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_IdentificacionVehicular",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Sys_ConfiguracionVehicularId_FK = c.Int(nullable: false),
                        Placa = c.String(nullable: false, maxLength: 10),
                        AnioModelo = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular", t => t.Sys_ConfiguracionVehicularId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Sys_ConfiguracionVehicularId_FK)
                .Index(t => t.Placa, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_Remolques",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Sys_SubTipoRemolqueId_Fk = c.Int(nullable: false),
                        Placa = c.String(nullable: false, maxLength: 10),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque", t => t.Sys_SubTipoRemolqueId_Fk)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Sys_SubTipoRemolqueId_Fk)
                .Index(t => t.Placa, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_SegurosConfigurations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        AseguraCarga = c.String(maxLength: 250),
                        PolizaCarga = c.String(maxLength: 120),
                        AseguraRespCivil = c.String(maxLength: 250),
                        PolizaRespCivil = c.String(maxLength: 120),
                        AseguraMedAmbiente = c.String(maxLength: 250),
                        PolizaMedAmbiente = c.String(maxLength: 120),
                        PrimaSeguro = c.Decimal(precision: 18, scale: 2),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_CompanyId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_SegurosConfigurations", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_Remolques", "Sys_SubTipoRemolqueId_Fk", "dbo.Tb_Sys_SAT_CPorte_SubTipoRemolque");
            DropForeignKey("dbo.Tb_Cat_Remolques", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "Sys_ConfiguracionVehicularId_FK", "dbo.Tb_Sys_SAT_CPorte_ConfiguracionVehicular");
            DropForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_SegurosConfigurations", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_Remolques", new[] { "Placa" });
            DropIndex("dbo.Tb_Cat_Remolques", new[] { "Sys_SubTipoRemolqueId_Fk" });
            DropIndex("dbo.Tb_Cat_Remolques", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_Cat_IdentificacionVehicular", new[] { "Placa" });
            DropIndex("dbo.Tb_Cat_IdentificacionVehicular", new[] { "Sys_ConfiguracionVehicularId_FK" });
            DropIndex("dbo.Tb_Cat_IdentificacionVehicular", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_SegurosConfigurations");
            DropTable("dbo.Tb_Cat_Remolques");
            DropTable("dbo.Tb_Cat_IdentificacionVehicular");
        }
    }
}
