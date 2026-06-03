namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_FacturacionSolicitud_FK : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "SAT_TypeDocument_Id" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "TypeInvoice_Id" });
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocumentId_FK");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoiceId_FK");
            RenameColumn(table: "dbo.Tb_Cre_FacturacionSolicitud", name: "SAT_TypeDocument_Id", newName: "SAT_TypeDocumentId_FK");
            RenameColumn(table: "dbo.Tb_Cre_FacturacionSolicitud", name: "TypeInvoice_Id", newName: "TypeInvoiceId_FK");
            AddColumn("dbo.Tb_Cre_FacturacionDetalleVenta", "ArticleId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Total", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Subtotal", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "IVA", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "PorcentajeIVA", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "CustomerId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "WarehouseId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "BankId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdBanco", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocumentId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoiceId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoiceId_FK");
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocumentId_FK");
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "CustomerId_FK");
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "WarehouseId_FK");
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "BankId_FK");
            CreateIndex("dbo.Tb_Cre_FacturacionDetalleVenta", "ArticleId_FK");
            AddForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "BankId_FK", "dbo.Tb_Bk_Bank", "Id");
            AddForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "CustomerId_FK", "dbo.Tb_Cat_Customer", "Id");
            AddForeignKey("dbo.Tb_Cre_FacturacionDetalleVenta", "ArticleId_FK", "dbo.Tb_Cat_Article", "Id");
            AddForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse", "Id");
            DropColumn("dbo.Tb_Cre_FacturacionDetalleVenta", "IdArticulo");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdSucursal");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdPublicoEnGeneral");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "NombreCliente");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Estado");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Ciudad");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Colonia");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "CP");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Pago");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Pago", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "CP", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Colonia", c => c.String());
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Ciudad", c => c.String());
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "Estado", c => c.String());
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "NombreCliente", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdPublicoEnGeneral", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdSucursal", c => c.Int());
            AddColumn("dbo.Tb_Cre_FacturacionDetalleVenta", "IdArticulo", c => c.String(nullable: false));
            DropForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cre_FacturacionDetalleVenta", "ArticleId_FK", "dbo.Tb_Cat_Article");
            DropForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "CustomerId_FK", "dbo.Tb_Cat_Customer");
            DropForeignKey("dbo.Tb_Cre_FacturacionSolicitud", "BankId_FK", "dbo.Tb_Bk_Bank");
            DropIndex("dbo.Tb_Cre_FacturacionDetalleVenta", new[] { "ArticleId_FK" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "BankId_FK" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "WarehouseId_FK" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "CustomerId_FK" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "SAT_TypeDocumentId_FK" });
            DropIndex("dbo.Tb_Cre_FacturacionSolicitud", new[] { "TypeInvoiceId_FK" });
            AlterColumn("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoiceId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocumentId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_FacturacionSolicitud", "IdBanco", c => c.Int());
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "BankId_FK");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "WarehouseId_FK");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "CustomerId_FK");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "PorcentajeIVA");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "IVA");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Subtotal");
            DropColumn("dbo.Tb_Cre_FacturacionSolicitud", "Total");
            DropColumn("dbo.Tb_Cre_FacturacionDetalleVenta", "ArticleId_FK");
            RenameColumn(table: "dbo.Tb_Cre_FacturacionSolicitud", name: "TypeInvoiceId_FK", newName: "TypeInvoice_Id");
            RenameColumn(table: "dbo.Tb_Cre_FacturacionSolicitud", name: "SAT_TypeDocumentId_FK", newName: "SAT_TypeDocument_Id");
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoiceId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocumentId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "TypeInvoice_Id");
            CreateIndex("dbo.Tb_Cre_FacturacionSolicitud", "SAT_TypeDocument_Id");
        }
    }
}
