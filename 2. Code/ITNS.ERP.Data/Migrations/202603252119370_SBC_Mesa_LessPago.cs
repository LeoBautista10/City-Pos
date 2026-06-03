namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Mesa_LessPago : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_POS_LessPagoBalanceItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_POSLessPagoBalanceId_FK = c.Int(nullable: false),
                        IdMiembro = c.String(maxLength: 20),
                        NombreDelCliente = c.String(maxLength: 120),
                        NumeroDePedido = c.String(maxLength: 20),
                        NumeroDeTelefonoAntiguo = c.String(maxLength: 13),
                        NumeroDeTelefonoActual = c.String(maxLength: 13),
                        IdDispositivo = c.String(maxLength: 10),
                        ModeloDeCelular = c.String(maxLength: 60),
                        PrecioConIva = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PagoInicial = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MontoFinanciado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PlazosPagados = c.Int(nullable: false),
                        MontoPagado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Remanente = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MontoTotalDeLaDeuda = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PlanDePagos = c.Int(nullable: false),
                        EstaVencido = c.Boolean(),
                        MetodoDeFinanciamiento = c.String(nullable: false, maxLength: 60),
                        FechaDeCompra = c.DateTime(nullable: false),
                        Imei = c.String(maxLength: 20),
                        Tienda = c.String(maxLength: 60),
                        Vendedor = c.String(maxLength: 60),
                        Status = c.Int(nullable: false),
                        SA_POSId_FK = c.Int(),
                        SA_POSItemId_FK = c.Int(),
                        Cat_ItemId_FK = c.Int(),
                        WHS_BranchOfficeId_FK = c.Int(),
                        DeviceFoundIn_WHS_BranchId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Article", t => t.Cat_ItemId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.DeviceFoundIn_WHS_BranchId_FK)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId_FK)
                .ForeignKey("dbo.Tb_SA_POSItems", t => t.SA_POSItemId_FK)
                .ForeignKey("dbo.Tb_SA_POS_LessPagoBalance", t => t.SA_POSLessPagoBalanceId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WHS_BranchOfficeId_FK)
                .Index(t => t.SA_POSLessPagoBalanceId_FK)
                .Index(t => t.SA_POSId_FK)
                .Index(t => t.SA_POSItemId_FK)
                .Index(t => t.Cat_ItemId_FK)
                .Index(t => t.WHS_BranchOfficeId_FK)
                .Index(t => t.DeviceFoundIn_WHS_BranchId_FK);
            
            CreateTable(
                "dbo.Tb_SA_POS_LessPagoBalance",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Folio = c.Int(nullable: false),
                        TrasanccionDate = c.DateTime(nullable: false),
                        Status = c.Int(nullable: false),
                        QuantityDevices = c.Int(nullable: false),
                        CFDI_InvoiceId_FK = c.Int(),
                        MetodoFinanciamiento = c.Int(nullable: false),
                        LastSync = c.DateTime(),
                        TotalTickets = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalFactura = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_Invoice", t => t.CFDI_InvoiceId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Folio }, unique: true)
                .Index(t => t.CFDI_InvoiceId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalanceItems", "WHS_BranchOfficeId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalanceItems", "SA_POSLessPagoBalanceId_FK", "dbo.Tb_SA_POS_LessPagoBalance");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalance", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalance", "CFDI_InvoiceId_FK", "dbo.Tb_CFDI_Invoice");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalanceItems", "SA_POSItemId_FK", "dbo.Tb_SA_POSItems");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalanceItems", "SA_POSId_FK", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalanceItems", "DeviceFoundIn_WHS_BranchId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_SA_POS_LessPagoBalanceItems", "Cat_ItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_SA_POS_LessPagoBalance", new[] { "CFDI_InvoiceId_FK" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalance", new[] { "Cat_CompanyId_FK", "Folio" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalanceItems", new[] { "DeviceFoundIn_WHS_BranchId_FK" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalanceItems", new[] { "WHS_BranchOfficeId_FK" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalanceItems", new[] { "Cat_ItemId_FK" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalanceItems", new[] { "SA_POSItemId_FK" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalanceItems", new[] { "SA_POSId_FK" });
            DropIndex("dbo.Tb_SA_POS_LessPagoBalanceItems", new[] { "SA_POSLessPagoBalanceId_FK" });
            DropTable("dbo.Tb_SA_POS_LessPagoBalance");
            DropTable("dbo.Tb_SA_POS_LessPagoBalanceItems");
        }
    }
}
