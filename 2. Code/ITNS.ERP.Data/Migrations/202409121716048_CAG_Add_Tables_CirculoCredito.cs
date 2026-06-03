namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Add_Tables_CirculoCredito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_CirculoCredito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FolioConsulta = c.Int(nullable: false),
                        FolioConsultaOtorgante = c.Int(nullable: false),
                        ClaveOtorgante = c.Int(nullable: false),
                        DeclaracionesConsumidor = c.String(),
                        Cre_CC_Persona_FK = c.Int(nullable: false),
                        Cre_CC_Cliente_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.Cre_CC_Cliente_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_CirculoCreditoPersona", t => t.Cre_CC_Persona_FK, cascadeDelete: true)
                .Index(t => t.Cre_CC_Persona_FK)
                .Index(t => t.Cre_CC_Cliente_FK);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoConsulta",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaConsulta = c.DateTime(nullable: false),
                        NombreOtorgante = c.String(nullable: false, maxLength: 100),
                        TelefonoOtorgante = c.String(nullable: false, maxLength: 15),
                        TipoCredito = c.String(nullable: false, maxLength: 100),
                        Cre_Cat_CC_UnidadMonetaria_FK = c.Int(nullable: false),
                        ImporteCredito = c.Single(nullable: false),
                        Cre_Cat_CC_TipoResponsabilidad_FK = c.Int(nullable: false),
                        Cre_CirculoCredito_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoTipoResponsabilidad", t => t.Cre_Cat_CC_TipoResponsabilidad_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria", t => t.Cre_Cat_CC_UnidadMonetaria_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_CirculoCredito", t => t.Cre_CirculoCredito_FK, cascadeDelete: true)
                .Index(t => t.Cre_Cat_CC_UnidadMonetaria_FK)
                .Index(t => t.Cre_Cat_CC_TipoResponsabilidad_FK)
                .Index(t => t.Cre_CirculoCredito_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoTipoResponsabilidad",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoCreditos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaActualizacion = c.DateTime(nullable: false),
                        RegistroImpugnado = c.Int(nullable: false),
                        NombreOtorgante = c.String(nullable: false, maxLength: 100),
                        CuentaActual = c.String(nullable: false, maxLength: 100),
                        Cre_Cat_CC_TipoResponsabilidad_FK = c.Int(nullable: false),
                        Cre_Cat_CC_TipoCuenta_FK = c.Int(nullable: false),
                        Cre_Cat_CC_TipoCredito_FK = c.Int(nullable: false),
                        Cre_Cat_CC_UnidadMonetaria_FK = c.Int(nullable: false),
                        ValorActivoValuacion = c.Int(nullable: false),
                        NumeroPagos = c.Int(nullable: false),
                        Cre_Cat_CC_FrecuenciaPagos_FK = c.Int(nullable: false),
                        MontoPagar = c.Single(nullable: false),
                        FechaAperturaCuenta = c.DateTime(nullable: false),
                        FechaUltimoPago = c.DateTime(nullable: false),
                        FechaUltimaCompra = c.DateTime(nullable: false),
                        FechaReporte = c.DateTime(nullable: false),
                        CreditoMaximo = c.Single(nullable: false),
                        SaldoActual = c.Single(nullable: false),
                        LimiteCredito = c.Single(nullable: false),
                        SaldoVencido = c.Single(nullable: false),
                        NumeroPagosVencidos = c.Int(nullable: false),
                        PagoActual = c.String(maxLength: 100),
                        HistoricoPagos = c.String(nullable: false, maxLength: 100),
                        TotalPagosReportados = c.Int(nullable: false),
                        PeorAtraso = c.Single(nullable: false),
                        FechaPeorAtraso = c.DateTime(nullable: false),
                        SaldoVencidoPeorAtraso = c.Single(nullable: false),
                        Cre_Cat_CC_Can_FK = c.Int(),
                        Cre_Cat_CC_Prevencion_FK = c.Int(nullable: false),
                        FechaCierreCuenta = c.DateTime(nullable: false),
                        Cre_CirculoCredito_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        CC_UnidadMonetaria_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_CirculoCreditoCAN", t => t.Cre_Cat_CC_Can_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoFrecuenciaPagos", t => t.Cre_Cat_CC_FrecuenciaPagos_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoPrevencion", t => t.Cre_Cat_CC_Prevencion_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoTipoCredito", t => t.Cre_Cat_CC_TipoCredito_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoTipoCuenta", t => t.Cre_Cat_CC_TipoCuenta_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoTipoResponsabilidad", t => t.Cre_Cat_CC_TipoResponsabilidad_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria", t => t.CC_UnidadMonetaria_Id)
                .ForeignKey("dbo.Tb_Cre_CirculoCredito", t => t.Cre_CirculoCredito_FK, cascadeDelete: true)
                .Index(t => t.Cre_Cat_CC_TipoResponsabilidad_FK)
                .Index(t => t.Cre_Cat_CC_TipoCuenta_FK)
                .Index(t => t.Cre_Cat_CC_TipoCredito_FK)
                .Index(t => t.Cre_Cat_CC_FrecuenciaPagos_FK)
                .Index(t => t.Cre_Cat_CC_Can_FK)
                .Index(t => t.Cre_Cat_CC_Prevencion_FK)
                .Index(t => t.Cre_CirculoCredito_FK)
                .Index(t => t.CC_UnidadMonetaria_Id);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoCAN",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        IdentificadorCAN = c.Int(nullable: false),
                        PrelacionOrigen = c.Int(nullable: false),
                        PrelacionActual = c.Int(nullable: false),
                        FechaAperturaCAN = c.DateTime(),
                        FechaCancelacionCAN = c.DateTime(nullable: false),
                        HistoricoCAN = c.Int(nullable: false),
                        FechaMACAN = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoFrecuenciaPagos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoPrevencion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoTipoCredito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoTipoCuenta",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Valor = c.String(nullable: false, maxLength: 50),
                        Moneda = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoEmpleos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreEmpresa = c.String(nullable: false, maxLength: 100),
                        Direccion = c.String(nullable: false, maxLength: 100),
                        ColoniaPoblacion = c.String(nullable: false, maxLength: 100),
                        DelegacionMunicipio = c.String(maxLength: 100),
                        Ciudad = c.String(nullable: false, maxLength: 100),
                        Estado = c.String(nullable: false, maxLength: 100),
                        CP = c.String(nullable: false, maxLength: 10),
                        NumeroTelefono = c.String(nullable: false, maxLength: 15),
                        Extension = c.String(nullable: false, maxLength: 100),
                        Fax = c.String(nullable: false, maxLength: 100),
                        Puesto = c.String(nullable: false, maxLength: 100),
                        FechaContratacion = c.DateTime(nullable: false),
                        Cre_Cat_CC_UnidadMonetaria_FK = c.Int(nullable: false),
                        SalarioMensual = c.Single(nullable: false),
                        FechaUltimoDiaEmpleo = c.DateTime(nullable: false),
                        FechaVerificacionEmpleo = c.DateTime(nullable: false),
                        Cre_CirculoCredito_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria", t => t.Cre_Cat_CC_UnidadMonetaria_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_CirculoCredito", t => t.Cre_CirculoCredito_FK, cascadeDelete: true)
                .Index(t => t.Cre_Cat_CC_UnidadMonetaria_FK)
                .Index(t => t.Cre_CirculoCredito_FK);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoDomicilios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Direccion = c.String(nullable: false, maxLength: 100),
                        ColoniaPoblacion = c.String(nullable: false, maxLength: 100),
                        DelegacionMunicipio = c.String(nullable: false, maxLength: 100),
                        Ciudad = c.String(nullable: false, maxLength: 100),
                        Estado = c.String(nullable: false, maxLength: 10),
                        CP = c.String(nullable: false, maxLength: 100),
                        FechaResidencia = c.DateTime(nullable: false),
                        FechaRegistroDomicilio = c.DateTime(nullable: false),
                        NumeroTelefono = c.String(nullable: false, maxLength: 15),
                        Cre_Cat_CC_TipoDomicilio_FK = c.Int(nullable: false),
                        Cre_Cat_CC_TipoAsentamiento_FK = c.Int(nullable: false),
                        Cre_CirculoCredito_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoTipoAsentamiento", t => t.Cre_Cat_CC_TipoAsentamiento_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoTipoDomicilio", t => t.Cre_Cat_CC_TipoDomicilio_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_CirculoCredito", t => t.Cre_CirculoCredito_FK, cascadeDelete: true)
                .Index(t => t.Cre_Cat_CC_TipoDomicilio_FK)
                .Index(t => t.Cre_Cat_CC_TipoAsentamiento_FK)
                .Index(t => t.Cre_CirculoCredito_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoTipoAsentamiento",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoTipoDomicilio",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoPersona",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ApellidoPaterno = c.String(nullable: false, maxLength: 100),
                        ApellidoMaterno = c.String(nullable: false, maxLength: 100),
                        Nombres = c.String(nullable: false, maxLength: 100),
                        FechaNacimiento = c.DateTime(nullable: false),
                        RFC = c.String(nullable: false, maxLength: 15),
                        Nacionalidad = c.String(nullable: false, maxLength: 5),
                        Cre_Cat_CC_ResidenciaId_FK = c.Int(nullable: false),
                        Cre_Cat_CC_EstadoCivil_FK = c.Int(nullable: false),
                        Sexo = c.Int(nullable: false),
                        NumeroDependientes = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoEstadoCivil", t => t.Cre_Cat_CC_EstadoCivil_FK, cascadeDelete: true)
                .ForeignKey("dbo.Tb_Cre_Cat_CirculoCreditoResidencia", t => t.Cre_Cat_CC_ResidenciaId_FK, cascadeDelete: true)
                .Index(t => t.Cre_Cat_CC_ResidenciaId_FK)
                .Index(t => t.Cre_Cat_CC_EstadoCivil_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoEstadoCivil",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoResidencia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Clave = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoScore",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreScore = c.String(nullable: false),
                        valor = c.Int(nullable: false),
                        Cre_CirculoCredito_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_CirculoCredito", t => t.Cre_CirculoCredito_FK, cascadeDelete: true)
                .Index(t => t.Cre_CirculoCredito_FK);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoScoreRazones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Razon = c.String(nullable: false),
                        Descripcion = c.String(nullable: false),
                        Cre_CC_Score_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_CirculoCreditoScore", t => t.Cre_CC_Score_FK, cascadeDelete: true)
                .Index(t => t.Cre_CC_Score_FK);
            
            AddColumn("dbo.Tb_Cre_Credito", "CirculoCredito_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_Credito", "CalifCirculoCredito", c => c.Decimal(precision: 18, scale: 2));
            CreateIndex("dbo.Tb_Cre_Credito", "CirculoCredito_FK");
            AddForeignKey("dbo.Tb_Cre_Credito", "CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito", "Id", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Credito", "CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoScore", "Cre_CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Cre_CC_Score_FK", "dbo.Tb_Cre_CirculoCreditoScore");
            DropForeignKey("dbo.Tb_Cre_CirculoCredito", "Cre_CC_Persona_FK", "dbo.Tb_Cre_CirculoCreditoPersona");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoPersona", "Cre_Cat_CC_ResidenciaId_FK", "dbo.Tb_Cre_Cat_CirculoCreditoResidencia");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoPersona", "Cre_Cat_CC_EstadoCivil_FK", "dbo.Tb_Cre_Cat_CirculoCreditoEstadoCivil");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoDomicilios", "Cre_CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoDomicilios", "Cre_Cat_CC_TipoDomicilio_FK", "dbo.Tb_Cre_Cat_CirculoCreditoTipoDomicilio");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoDomicilios", "Cre_Cat_CC_TipoAsentamiento_FK", "dbo.Tb_Cre_Cat_CirculoCreditoTipoAsentamiento");
            DropForeignKey("dbo.Tb_Cre_CirculoCredito", "Cre_CC_Cliente_FK", "dbo.Tb_Cre_Cliente");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoConsulta", "Cre_CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoConsulta", "Cre_Cat_CC_UnidadMonetaria_FK", "dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoConsulta", "Cre_Cat_CC_TipoResponsabilidad_FK", "dbo.Tb_Cre_Cat_CirculoCreditoTipoResponsabilidad");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoEmpleos", "Cre_CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoEmpleos", "Cre_Cat_CC_UnidadMonetaria_FK", "dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "CC_UnidadMonetaria_Id", "dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_Cat_CC_TipoResponsabilidad_FK", "dbo.Tb_Cre_Cat_CirculoCreditoTipoResponsabilidad");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_Cat_CC_TipoCuenta_FK", "dbo.Tb_Cre_Cat_CirculoCreditoTipoCuenta");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_Cat_CC_TipoCredito_FK", "dbo.Tb_Cre_Cat_CirculoCreditoTipoCredito");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_Cat_CC_Prevencion_FK", "dbo.Tb_Cre_Cat_CirculoCreditoPrevencion");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_Cat_CC_FrecuenciaPagos_FK", "dbo.Tb_Cre_Cat_CirculoCreditoFrecuenciaPagos");
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoCreditos", "Cre_Cat_CC_Can_FK", "dbo.Tb_Cre_CirculoCreditoCAN");
            DropIndex("dbo.Tb_Cre_CirculoCreditoScoreRazones", new[] { "Cre_CC_Score_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoScore", new[] { "Cre_CirculoCredito_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoPersona", new[] { "Cre_Cat_CC_EstadoCivil_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoPersona", new[] { "Cre_Cat_CC_ResidenciaId_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoDomicilios", new[] { "Cre_CirculoCredito_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoDomicilios", new[] { "Cre_Cat_CC_TipoAsentamiento_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoDomicilios", new[] { "Cre_Cat_CC_TipoDomicilio_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoEmpleos", new[] { "Cre_CirculoCredito_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoEmpleos", new[] { "Cre_Cat_CC_UnidadMonetaria_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "CC_UnidadMonetaria_Id" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_CirculoCredito_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_Cat_CC_Prevencion_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_Cat_CC_Can_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_Cat_CC_FrecuenciaPagos_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_Cat_CC_TipoCredito_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_Cat_CC_TipoCuenta_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoCreditos", new[] { "Cre_Cat_CC_TipoResponsabilidad_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoConsulta", new[] { "Cre_CirculoCredito_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoConsulta", new[] { "Cre_Cat_CC_TipoResponsabilidad_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCreditoConsulta", new[] { "Cre_Cat_CC_UnidadMonetaria_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCredito", new[] { "Cre_CC_Cliente_FK" });
            DropIndex("dbo.Tb_Cre_CirculoCredito", new[] { "Cre_CC_Persona_FK" });
            DropIndex("dbo.Tb_Cre_Credito", new[] { "CirculoCredito_FK" });
            DropColumn("dbo.Tb_Cre_Credito", "CalifCirculoCredito");
            DropColumn("dbo.Tb_Cre_Credito", "CirculoCredito_FK");
            DropTable("dbo.Tb_Cre_CirculoCreditoScoreRazones");
            DropTable("dbo.Tb_Cre_CirculoCreditoScore");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoResidencia");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoEstadoCivil");
            DropTable("dbo.Tb_Cre_CirculoCreditoPersona");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoTipoDomicilio");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoTipoAsentamiento");
            DropTable("dbo.Tb_Cre_CirculoCreditoDomicilios");
            DropTable("dbo.Tb_Cre_CirculoCreditoEmpleos");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoUnidadMonetaria");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoTipoCuenta");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoTipoCredito");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoPrevencion");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoFrecuenciaPagos");
            DropTable("dbo.Tb_Cre_CirculoCreditoCAN");
            DropTable("dbo.Tb_Cre_CirculoCreditoCreditos");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoTipoResponsabilidad");
            DropTable("dbo.Tb_Cre_CirculoCreditoConsulta");
            DropTable("dbo.Tb_Cre_CirculoCredito");
        }
    }
}
