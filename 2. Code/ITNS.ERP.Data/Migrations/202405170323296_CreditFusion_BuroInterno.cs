namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreditFusion_BuroInterno : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_BuroInternoCelular",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NumCelular = c.String(),
                        Tipo = c.String(nullable: false, maxLength: 50),
                        Marca = c.String(nullable: false, maxLength: 50),
                        Modelo = c.String(nullable: false, maxLength: 50),
                        IMEI1 = c.String(nullable: false, maxLength: 50),
                        IMEI2 = c.String(maxLength: 50),
                        Ingreso = c.DateTime(nullable: false),
                        Liberacion = c.DateTime(),
                        TipoBloqueo = c.Int(nullable: false),
                        EstatusBuro = c.Int(nullable: false),
                        UserIngreso = c.Int(nullable: false),
                        ComentarioIngreso = c.String(nullable: false, maxLength: 50),
                        UserLiberacion = c.Int(),
                        ComentarioLiberacion = c.String(maxLength: 50),
                        ClienteId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId_FK)
                .Index(t => t.ClienteId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_BuroInternoPersona",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ingreso = c.DateTime(nullable: false),
                        Liberacion = c.DateTime(),
                        TipoBloqueo = c.Int(nullable: false),
                        EstatusBuro = c.Int(nullable: false),
                        UserIngreso = c.Int(nullable: false),
                        ComentarioIngreso = c.String(nullable: false, maxLength: 100),
                        UserLiberacion = c.Int(),
                        ComentarioLiberacion = c.String(maxLength: 100),
                        ClienteId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId_FK)
                .Index(t => t.ClienteId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Plazos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SemanasPlazo = c.Int(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
            AddColumn("dbo.Tb_Cre_Credito", "TipoCredito", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_Credito", "Enagnche", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_Parametros", "Categoria", c => c.String(nullable: false, maxLength: 100));
            AddColumn("dbo.Tb_Cre_Parametros", "Tipo", c => c.String(nullable: false, maxLength: 25));
            AddColumn("dbo.Tb_Cre_Parametros", "CantidadDecimales", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cre_Credito", "CalifBuroCredito", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MinCalifMin", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MinCalifMax", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MinCreditoMax", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MedCalifMin", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MedCalifMax", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MedCreditoMax", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "AltoCalifMin", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "AltoCalifMax", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "AltoCreditoMax", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Credito", "MontoPreAutorizado", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_Cre_Parametros", "Descripcion", c => c.String(nullable: false, maxLength: 500));
            CreateIndex("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Plazos", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_BuroInternoPersona", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropForeignKey("dbo.Tb_Cre_BuroInternoCelular", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropIndex("dbo.Tb_Cre_Plazos", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_ProdComisiones", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_BuroInternoPersona", new[] { "ClienteId_FK" });
            DropIndex("dbo.Tb_Cre_BuroInternoCelular", new[] { "ClienteId_FK" });
            AlterColumn("dbo.Tb_Cre_Parametros", "Descripcion", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Tb_Cre_Credito", "MontoPreAutorizado", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "AltoCreditoMax", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "AltoCalifMax", c => c.Double(nullable: false));
            AlterColumn("dbo.Tb_Cre_Credito", "AltoCalifMin", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "MedCreditoMax", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "MedCalifMax", c => c.Double(nullable: false));
            AlterColumn("dbo.Tb_Cre_Credito", "MedCalifMin", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "MinCreditoMax", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "MinCalifMax", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "MinCalifMin", c => c.Double());
            AlterColumn("dbo.Tb_Cre_Credito", "CalifBuroCredito", c => c.Double(nullable: false));
            DropColumn("dbo.Tb_Cre_Parametros", "CantidadDecimales");
            DropColumn("dbo.Tb_Cre_Parametros", "Tipo");
            DropColumn("dbo.Tb_Cre_Parametros", "Categoria");
            DropColumn("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK");
            DropColumn("dbo.Tb_Cre_Credito", "Enagnche");
            DropColumn("dbo.Tb_Cre_Credito", "TipoCredito");
            DropTable("dbo.Tb_Cre_Plazos");
            DropTable("dbo.Tb_Cre_BuroInternoPersona");
            DropTable("dbo.Tb_Cre_BuroInternoCelular");
        }
    }
}
