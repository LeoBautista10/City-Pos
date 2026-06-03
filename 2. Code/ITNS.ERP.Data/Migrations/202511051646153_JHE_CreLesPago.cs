namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreLesPago : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_LesPagoCarga",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TipoOperacion = c.Int(nullable: false),
                        Estatus = c.Int(nullable: false),
                        RegistrosTotales = c.Int(nullable: false),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_LesPagoCargaDetalle",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PathFactura = c.String(),
                        PathFacturaCfdi = c.String(),
                        NumeroPedido = c.String(),
                        TiempoPedido = c.DateTime(nullable: false),
                        NombreCliente = c.String(),
                        Estado = c.String(),
                        Ciudad = c.String(),
                        Colonia = c.String(),
                        CodigoPostal = c.String(),
                        DiasRetraso = c.Int(nullable: false),
                        Imei = c.String(),
                        IdDispositivo = c.String(),
                        CantidadVencida = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PlazosPagados = c.Int(nullable: false),
                        MontoPagado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ImporteDeuda = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DeudaPendiente = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NumeroTelefonoAntiguo = c.String(),
                        NumeroTelefonoActual = c.String(),
                        SegundoContacto = c.String(),
                        NumeroTelefonoSegundoContacto = c.String(),
                        MarcaCelular = c.String(),
                        ModeloCelular = c.String(),
                        PrecioConIva = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PrimerPagoCelular = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MontoFinanciado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PlanDePagoMontoAdeudado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MontoAdeudado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NombreTienda = c.String(),
                        EmpleadoVentas = c.String(),
                        CorreoCliente = c.String(),
                        CreLesPagoCargaId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_LesPagoCarga", t => t.CreLesPagoCargaId_FK)
                .Index(t => t.CreLesPagoCargaId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_LesPagoCargaDetalle", "CreLesPagoCargaId_FK", "dbo.Tb_Cre_LesPagoCarga");
            DropIndex("dbo.Tb_Cre_LesPagoCargaDetalle", new[] { "CreLesPagoCargaId_FK" });
            DropTable("dbo.Tb_Cre_LesPagoCargaDetalle");
            DropTable("dbo.Tb_Cre_LesPagoCarga");
        }
    }
}
