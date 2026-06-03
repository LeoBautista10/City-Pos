namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_TB_Cat_TiposFigura : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_TiposFigura",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Sys_TipoFiguraId_FK = c.Int(nullable: false),
                        RFCFigura = c.String(nullable: false, maxLength: 15),
                        NumeroLiciencia = c.String(nullable: false, maxLength: 30),
                        NombreFigura = c.String(nullable: false, maxLength: 60),
                        Cat_CityId_FK = c.Int(nullable: false),
                        Street = c.String(nullable: false, maxLength: 250),
                        OutdoorNumber = c.String(nullable: false, maxLength: 6),
                        InteriorNumber = c.String(maxLength: 6),
                        ReferenceStreet = c.String(nullable: false, maxLength: 250),
                        Colony = c.String(maxLength: 250),
                        PostalCode = c.String(nullable: false, maxLength: 12),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.Cat_CityId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_TiposFigura", t => t.Sys_TipoFiguraId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Sys_TipoFiguraId_FK)
                .Index(t => t.Cat_CityId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_TiposFigura", "Sys_TipoFiguraId_FK", "dbo.Tb_Sys_SAT_CPorte_TiposFigura");
            DropForeignKey("dbo.Tb_Cat_TiposFigura", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cat_TiposFigura", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_TiposFigura", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_Cat_TiposFigura", new[] { "Sys_TipoFiguraId_FK" });
            DropIndex("dbo.Tb_Cat_TiposFigura", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_TiposFigura");
        }
    }
}
