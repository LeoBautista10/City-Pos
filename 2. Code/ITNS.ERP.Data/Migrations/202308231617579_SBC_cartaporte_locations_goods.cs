namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_cartaporte_locations_goods : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CFDI_InvoiceTransferInformation_Locations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CFDI_InvoiceTransferInformationId_FK = c.Int(nullable: false),
                        TipoUbicacion = c.Int(nullable: false),
                        ID_Ubicacion = c.String(nullable: false, maxLength: 10),
                        RFC_RemitenteDestinatario = c.String(maxLength: 15),
                        NombreRemitenteDestinatario = c.String(maxLength: 120),
                        NumRegIdTrib = c.String(maxLength: 40),
                        ResidenciaFiscalId_FK = c.Int(nullable: false),
                        FechaHora_SalidaLlegada = c.DateTime(nullable: false),
                        DistanciaRecorrida = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Street = c.String(nullable: false, maxLength: 100),
                        OutdoorNumber = c.String(maxLength: 10),
                        InteriorNumber = c.String(maxLength: 10),
                        Colony = c.String(nullable: false, maxLength: 120),
                        CityId_FK = c.Int(nullable: false),
                        Reference = c.String(maxLength: 250),
                        PostalCode = c.String(nullable: false, maxLength: 12),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", t => t.CFDI_InvoiceTransferInformationId_FK)
                .ForeignKey("dbo.Tb_Cat_City", t => t.CityId_FK)
                .ForeignKey("dbo.Tb_Cat_Country", t => t.ResidenciaFiscalId_FK)
                .Index(t => t.CFDI_InvoiceTransferInformationId_FK)
                .Index(t => t.ResidenciaFiscalId_FK)
                .Index(t => t.CityId_FK);
            
            CreateTable(
                "dbo.Tb_CFDI_InvoiceTransferInformation_Goods",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CFDI_InvoiceTransferInformationId_FK = c.Int(nullable: false),
                        BienesTransp = c.String(nullable: false, maxLength: 10),
                        ClaveSTCC = c.String(maxLength: 10),
                        Descripcion = c.String(nullable: false, maxLength: 600),
                        Cantidad = c.Decimal(nullable: false, precision: 18, scale: 4),
                        UnitOfMeasureId_FK = c.Int(nullable: false),
                        Dimensiones = c.String(nullable: false, maxLength: 120),
                        Peso_Kg = c.Decimal(nullable: false, precision: 18, scale: 4),
                        MaterialPeligroso = c.Boolean(nullable: false),
                        CveMaterialPeligroso = c.String(maxLength: 12),
                        TipoEmbalajeId_FK = c.Int(nullable: false),
                        DescripEmbalaje = c.String(nullable: false, maxLength: 100),
                        ValorMercancia = c.Decimal(precision: 18, scale: 6),
                        CurrencyId_FK = c.Int(nullable: false),
                        FraccionArancelaria = c.String(maxLength: 15),
                        UUIDComercioExt = c.String(maxLength: 15),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", t => t.CFDI_InvoiceTransferInformationId_FK)
                .ForeignKey("dbo.Tb_Cat_Currency", t => t.CurrencyId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_TipoEmbalaje", t => t.TipoEmbalajeId_FK)
                .ForeignKey("dbo.Tb_Cat_UnitOfMeasure", t => t.UnitOfMeasureId_FK)
                .Index(t => t.CFDI_InvoiceTransferInformationId_FK)
                .Index(t => t.UnitOfMeasureId_FK)
                .Index(t => t.TipoEmbalajeId_FK)
                .Index(t => t.CurrencyId_FK);
            
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "PesoBrutoTotal", c => c.Decimal(precision: 18, scale: 3));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "NumTotalMercancias", c => c.Int());
            CreateIndex("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK");
            AddForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK", "dbo.Tb_Cat_UnitOfMeasure", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "ResidenciaFiscalId_FK", "dbo.Tb_Cat_Country");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "CityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", "CFDI_InvoiceTransferInformationId_FK", "dbo.Tb_CFDI_InvoiceTransferInformation");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "UnitOfMeasureId_FK", "dbo.Tb_Cat_UnitOfMeasure");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "TipoEmbalajeId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoEmbalaje");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", "CFDI_InvoiceTransferInformationId_FK", "dbo.Tb_CFDI_InvoiceTransferInformation");
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "CurrencyId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "TipoEmbalajeId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "UnitOfMeasureId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Goods", new[] { "CFDI_InvoiceTransferInformationId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation", new[] { "UnitOfMeasureId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", new[] { "CityId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", new[] { "ResidenciaFiscalId_FK" });
            DropIndex("dbo.Tb_CFDI_InvoiceTransferInformation_Locations", new[] { "CFDI_InvoiceTransferInformationId_FK" });
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "NumTotalMercancias");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "UnitOfMeasureId_FK");
            DropColumn("dbo.Tb_CFDI_InvoiceTransferInformation", "PesoBrutoTotal");
            DropTable("dbo.Tb_CFDI_InvoiceTransferInformation_Goods");
            DropTable("dbo.Tb_CFDI_InvoiceTransferInformation_Locations");
        }
    }
}
