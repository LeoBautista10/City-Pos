namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_FacturacionSolicitud : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_FacturacionDetalleVenta",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cantidad = c.Int(nullable: false),
                        IdArticulo = c.Int(nullable: false),
                        Descripcion = c.String(nullable: false),
                        ValorUnitario = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Importe = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IVA = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreFacturacionSolicitudId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        CreFacturacionSolicitud_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_FacturacionSolicitud", t => t.CreFacturacionSolicitud_Id)
                .Index(t => t.CreFacturacionSolicitud_Id);
            
            CreateTable(
                "dbo.Tb_Cre_FacturacionSolicitud",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Empresa = c.Int(nullable: false),
                        Estatus = c.Int(nullable: false),
                        Folio = c.String(maxLength: 100),
                        UUID = c.String(maxLength: 100),
                        Path = c.String(maxLength: 100),
                        NombreDocumento = c.String(maxLength: 100),
                        NombreCFDI = c.String(maxLength: 100),
                        IdSucursal = c.Int(),
                        IdPublicoEnGeneral = c.Int(nullable: false),
                        NombreCliente = c.String(nullable: false),
                        Estado = c.String(),
                        Ciudad = c.String(),
                        Colonia = c.String(),
                        CP = c.String(nullable: false),
                        IdBanco = c.Int(),
                        IdFactura = c.Int(),
                        Pago = c.Decimal(precision: 18, scale: 2),
                        Observaciones = c.String(),
                        TypeInvoiceId_FK = c.Int(nullable: false),
                        SAT_TypeDocumentId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        SAT_TypeDocument_Id = c.Int(),
                        TypeInvoice_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sys_SAT_TypeDocument", t => t.SAT_TypeDocument_Id)
                .ForeignKey("dbo.Tb_Sys_TypeInvoice", t => t.TypeInvoice_Id)
                .Index(t => t.SAT_TypeDocument_Id)
                .Index(t => t.TypeInvoice_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoice_Id", "dbo.Tb_Sys_TypeInvoice");
            DropForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocument_Id", "dbo.Tb_Sys_SAT_TypeDocument");
            DropForeignKey("dbo.Tb_Cre_FacturacionDetalleVenta", "CreFacturacionSolicitud_Id", "dbo.Tb_Cre_FacturacionSolicitud");
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "TypeInvoice_Id" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "SAT_TypeDocument_Id" });
            DropIndex("dbo.Tb_Cre_FacturacionDetalleVenta", new[] { "CreFacturacionSolicitud_Id" });
            DropTable("dbo.Tb_Cre_FacturacionSolicitud");
            DropTable("dbo.Tb_Cre_FacturacionDetalleVenta");
        }
    }
}
