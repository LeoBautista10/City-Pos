namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Base_de_datos_Creditos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Credito",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreProducto = c.String(nullable: false, maxLength: 100),
                        DescripcionProducto = c.String(nullable: false, maxLength: 500),
                        MontoMaximoCredito = c.Decimal(nullable: false, precision: 18, scale: 6),
                        CalifBuroCredito = c.Double(nullable: false),
                        InteresOrdinarioAnual = c.Decimal(nullable: false, precision: 18, scale: 6),
                        DiasGracia = c.Int(nullable: false),
                        DiasFraude = c.Int(nullable: false),
                        SemanasPlazo = c.Int(nullable: false),
                        Tipo = c.Int(nullable: false),
                        ReactivacionLinea = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalCredito = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalCapital = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalIntereses = c.Decimal(nullable: false, precision: 18, scale: 6),
                        TotalEnganche = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CapitalPagado = c.Decimal(nullable: false, precision: 18, scale: 6),
                        InteresPagado = c.Decimal(nullable: false, precision: 18, scale: 6),
                        PathFotoEntrega = c.String(nullable: false, maxLength: 500),
                        EnganchePagado = c.Decimal(nullable: false, precision: 18, scale: 6),
                        MinCalifMin = c.Double(),
                        MinCalifMax = c.Double(),
                        MinCreditoMax = c.Double(),
                        MedCalifMin = c.Double(),
                        MedCalifMax = c.Double(nullable: false),
                        MedCreditoMax = c.Double(),
                        AltoCalifMin = c.Double(),
                        AltoCalifMax = c.Double(nullable: false),
                        AltoCreditoMax = c.Double(),
                        Activo = c.Boolean(nullable: false),
                        ClienteId_FK = c.Int(nullable: false),
                        ProductoId_FK = c.Int(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        WarehouseId_FK = c.Int(nullable: false),
                        VendedorId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cre_Producto", t => t.ProductoId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.VendedorId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WarehouseId_FK)
                .Index(t => t.ClienteId_FK)
                .Index(t => t.ProductoId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.WarehouseId_FK)
                .Index(t => t.VendedorId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Accesorios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventarioId_FK = c.Int(nullable: false),
                        CostoOriginal = c.Decimal(precision: 18, scale: 6),
                        PrecioOriginal = c.Decimal(precision: 18, scale: 6),
                        Evaluacion = c.Boolean(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Credito_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Credito_Id)
                .Index(t => t.Credito_Id);
            
            CreateTable(
                "dbo.Tb_Cre_Amortizacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaVencim = c.DateTime(nullable: false),
                        MontoTotal = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Capital = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Intereses = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Activo = c.Boolean(nullable: false),
                        FechaPago = c.DateTime(nullable: false),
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
                "dbo.Tb_Cre_PagoAmortizacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaPago = c.DateTime(nullable: false),
                        MontoPago = c.Decimal(nullable: false, precision: 18, scale: 6),
                        CanalPago = c.Int(nullable: false),
                        AmortizacionId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Amortizacion", t => t.AmortizacionId_FK)
                .Index(t => t.AmortizacionId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Cliente",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        ApPaterno = c.String(nullable: false, maxLength: 500),
                        ApMaterno = c.Decimal(nullable: false, precision: 18, scale: 6),
                        FechaNacimiento = c.DateTime(nullable: false),
                        DirCalle = c.String(nullable: false, maxLength: 100),
                        DirCol = c.String(nullable: false, maxLength: 100),
                        DirCiudad = c.String(nullable: false, maxLength: 100),
                        DirEstado = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false, maxLength: 100),
                        Telefono = c.String(nullable: false, maxLength: 20),
                        CURP = c.String(nullable: false, maxLength: 50),
                        INE = c.String(nullable: false, maxLength: 50),
                        Activo = c.Boolean(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .Index(t => t.CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Comprobantes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tipo = c.Int(nullable: false),
                        ImagePath = c.String(nullable: false, maxLength: 500),
                        Vigencia = c.DateTime(nullable: false),
                        Activo = c.Boolean(nullable: false),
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
                "dbo.Tb_Cre_ComprobantesRelacionados",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ImagePath = c.String(nullable: false, maxLength: 500),
                        ComprobantesId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Comprobantes", t => t.ComprobantesId_FK)
                .Index(t => t.ComprobantesId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_ConsultaBuro",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaConsulta = c.DateTime(nullable: false),
                        FechaFinVigencia = c.DateTime(nullable: false),
                        Calificacion = c.Double(nullable: false),
                        Activo = c.Boolean(nullable: false),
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
                "dbo.Tb_Cre_Referencias",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        ApPaterno = c.String(nullable: false, maxLength: 500),
                        ApMaterno = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Email = c.String(nullable: false, maxLength: 100),
                        Telefono = c.String(nullable: false, maxLength: 20),
                        Activo = c.Boolean(nullable: false),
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
                "dbo.Tb_Cre_Comisiones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Costo = c.Decimal(nullable: false, precision: 18, scale: 6),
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
                "dbo.Tb_Cre_Dispositivo",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventarioId_FK = c.Int(nullable: false),
                        Propiedad = c.Int(nullable: false),
                        Estatus = c.Int(nullable: false),
                        EstatusBloqueo = c.Int(nullable: false),
                        TipoCel = c.Int(nullable: false),
                        IMEI1 = c.String(nullable: false, maxLength: 50),
                        IMEI2 = c.String(maxLength: 50),
                        NumSerie = c.String(maxLength: 50),
                        CelMarca = c.String(maxLength: 50),
                        CelModelo = c.String(maxLength: 50),
                        CelColor = c.String(maxLength: 50),
                        CelCapacidad = c.String(maxLength: 50),
                        CostoOriginal = c.Decimal(precision: 18, scale: 6),
                        PrecioOriginal = c.Decimal(precision: 18, scale: 6),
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
                "dbo.Tb_Cre_CelFotos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 500),
                        FotoPath = c.String(nullable: false, maxLength: 500),
                        Activo = c.Boolean(nullable: false),
                        FechaAlta = c.DateTime(nullable: false),
                        FechaUltimaModificacion = c.DateTime(nullable: false),
                        DispositivoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Dispositivo", t => t.DispositivoId_FK)
                .Index(t => t.DispositivoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_Evaluacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Pregunta = c.String(nullable: false, maxLength: 500),
                        Reduccion = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Evaluacion = c.Boolean(nullable: false),
                        DispositivoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Dispositivo", t => t.DispositivoId_FK)
                .Index(t => t.DispositivoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_LogLlamadas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PersonaContactada = c.String(nullable: false, maxLength: 200),
                        Comentarios = c.String(nullable: false, maxLength: 500),
                        CompromisoPago = c.DateTime(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Credito_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Credito_Id)
                .Index(t => t.Credito_Id);
            
            CreateTable(
                "dbo.Tb_Cre_Producto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TipoCredito = c.Int(nullable: false),
                        NombreProducto = c.String(nullable: false, maxLength: 100),
                        DescripcionProducto = c.String(nullable: false, maxLength: 500),
                        MontoMaximoCredito = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Enganche = c.Decimal(nullable: false, precision: 18, scale: 6),
                        InteresOrdinarioAnual = c.Decimal(nullable: false, precision: 18, scale: 6),
                        DiasGracia = c.Int(nullable: false),
                        DiasFraude = c.Int(nullable: false),
                        ReactivacionLinea = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Activo = c.Boolean(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .Index(t => t.CompanyId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_ProdComisiones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Costo = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Activo = c.Boolean(nullable: false),
                        ProductoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Producto", t => t.ProductoId_FK)
                .Index(t => t.ProductoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_ProdPlazos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SemanasPlazo = c.Int(nullable: false),
                        Activo = c.Boolean(nullable: false),
                        ProductoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Producto", t => t.ProductoId_FK)
                .Index(t => t.ProductoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_ProdRangoBuro",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        CalifMin = c.Double(nullable: false),
                        CalifMax = c.Double(nullable: false),
                        MaxCredito = c.Decimal(nullable: false, precision: 18, scale: 6),
                        ProductoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Producto", t => t.ProductoId_FK)
                .Index(t => t.ProductoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_CanalesPublicidad",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CanalPago",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CelularEvaluacion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 500),
                        Reduccion = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Contratos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        FilePath = c.String(nullable: false, maxLength: 500),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_MensajesRecordatorios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Dias = c.String(nullable: false, maxLength: 500),
                        Email = c.Boolean(),
                        SMS = c.Boolean(),
                        WhatsApp = c.Boolean(),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Parametros",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        Valor = c.String(nullable: false, maxLength: 100),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_Publicidad",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        Canal = c.Int(nullable: false),
                        FotoPath = c.String(nullable: false, maxLength: 500),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_TipoProducto",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 100),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Credito", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cre_Credito", "VendedorId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cre_Credito", "ProductoId_FK", "dbo.Tb_Cre_Producto");
            DropForeignKey("dbo.Tb_Cre_ProdRangoBuro", "ProductoId_FK", "dbo.Tb_Cre_Producto");
            DropForeignKey("dbo.Tb_Cre_ProdPlazos", "ProductoId_FK", "dbo.Tb_Cre_Producto");
            DropForeignKey("dbo.Tb_Cre_Producto", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cre_ProdComisiones", "ProductoId_FK", "dbo.Tb_Cre_Producto");
            DropForeignKey("dbo.Tb_Cre_LogLlamadas", "Credito_Id", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_Evaluacion", "DispositivoId_FK", "dbo.Tb_Cre_Dispositivo");
            DropForeignKey("dbo.Tb_Cre_Dispositivo", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_CelFotos", "DispositivoId_FK", "dbo.Tb_Cre_Dispositivo");
            DropForeignKey("dbo.Tb_Cre_Comisiones", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_Credito", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cre_Credito", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropForeignKey("dbo.Tb_Cre_Referencias", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropForeignKey("dbo.Tb_Cre_ConsultaBuro", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropForeignKey("dbo.Tb_Cre_ComprobantesRelacionados", "ComprobantesId_FK", "dbo.Tb_Cre_Comprobantes");
            DropForeignKey("dbo.Tb_Cre_Comprobantes", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropForeignKey("dbo.Tb_Cre_Cliente", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cre_PagoAmortizacion", "AmortizacionId_FK", "dbo.Tb_Cre_Amortizacion");
            DropForeignKey("dbo.Tb_Cre_Amortizacion", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_Accesorios", "Credito_Id", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ProdRangoBuro", new[] { "ProductoId_FK" });
            DropIndex("dbo.Tb_Cre_ProdPlazos", new[] { "ProductoId_FK" });
            DropIndex("dbo.Tb_Cre_ProdComisiones", new[] { "ProductoId_FK" });
            DropIndex("dbo.Tb_Cre_Producto", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Cre_LogLlamadas", new[] { "Credito_Id" });
            DropIndex("dbo.Tb_Cre_Evaluacion", new[] { "DispositivoId_FK" });
            DropIndex("dbo.Tb_Cre_CelFotos", new[] { "DispositivoId_FK" });
            DropIndex("dbo.Tb_Cre_Dispositivo", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_Comisiones", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_Referencias", new[] { "ClienteId_FK" });
            DropIndex("dbo.Tb_Cre_ConsultaBuro", new[] { "ClienteId_FK" });
            DropIndex("dbo.Tb_Cre_ComprobantesRelacionados", new[] { "ComprobantesId_FK" });
            DropIndex("dbo.Tb_Cre_Comprobantes", new[] { "ClienteId_FK" });
            DropIndex("dbo.Tb_Cre_Cliente", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Cre_PagoAmortizacion", new[] { "AmortizacionId_FK" });
            DropIndex("dbo.Tb_Cre_Amortizacion", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_Accesorios", new[] { "Credito_Id" });
            DropIndex("dbo.Tb_Cre_Credito", new[] { "VendedorId_FK" });
            DropIndex("dbo.Tb_Cre_Credito", new[] { "WarehouseId_FK" });
            DropIndex("dbo.Tb_Cre_Credito", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Cre_Credito", new[] { "ProductoId_FK" });
            DropIndex("dbo.Tb_Cre_Credito", new[] { "ClienteId_FK" });
            DropTable("dbo.Tb_Cre_TipoProducto");
            DropTable("dbo.Tb_Cre_Publicidad");
            DropTable("dbo.Tb_Cre_Parametros");
            DropTable("dbo.Tb_Cre_MensajesRecordatorios");
            DropTable("dbo.Tb_Cre_Contratos");
            DropTable("dbo.Tb_Cre_CelularEvaluacion");
            DropTable("dbo.Tb_Cre_CanalPago");
            DropTable("dbo.Tb_Cre_CanalesPublicidad");
            DropTable("dbo.Tb_Cre_ProdRangoBuro");
            DropTable("dbo.Tb_Cre_ProdPlazos");
            DropTable("dbo.Tb_Cre_ProdComisiones");
            DropTable("dbo.Tb_Cre_Producto");
            DropTable("dbo.Tb_Cre_LogLlamadas");
            DropTable("dbo.Tb_Cre_Evaluacion");
            DropTable("dbo.Tb_Cre_CelFotos");
            DropTable("dbo.Tb_Cre_Dispositivo");
            DropTable("dbo.Tb_Cre_Comisiones");
            DropTable("dbo.Tb_Cre_Referencias");
            DropTable("dbo.Tb_Cre_ConsultaBuro");
            DropTable("dbo.Tb_Cre_ComprobantesRelacionados");
            DropTable("dbo.Tb_Cre_Comprobantes");
            DropTable("dbo.Tb_Cre_Cliente");
            DropTable("dbo.Tb_Cre_PagoAmortizacion");
            DropTable("dbo.Tb_Cre_Amortizacion");
            DropTable("dbo.Tb_Cre_Accesorios");
            DropTable("dbo.Tb_Cre_Credito");
        }
    }
}
