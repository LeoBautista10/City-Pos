namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTablesConektaEfectivo : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ConektaEfectivoOrdenDePago",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NumeroOrden = c.String(maxLength: 100),
                        Referencia = c.String(maxLength: 100),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 6),
                        FechaVencim = c.DateTime(nullable: false),
                        Estatus = c.Int(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_ConektaEfectivoConfig",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 50),
                        Valor = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_ConektaEfectivoLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Info = c.String(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_ConektaEfectivoTransacciones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tipo = c.Int(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Referencia1 = c.String(maxLength: 100),
                        Referencia2 = c.String(maxLength: 100),
                        Referencia3 = c.String(maxLength: 100),
                        Referencia4 = c.String(maxLength: 100),
                        Exitoso = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConektaEfectivoOrdenDePago", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ConektaEfectivoOrdenDePago", new[] { "CreditoId_FK" });
            DropTable("dbo.Tb_Cre_ConektaEfectivoTransacciones");
            DropTable("dbo.Tb_Cre_ConektaEfectivoLog");
            DropTable("dbo.Tb_Cre_ConektaEfectivoConfig");
            DropTable("dbo.Tb_Cre_ConektaEfectivoOrdenDePago");
        }
    }
}
