namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Cre_ReestructuraConfiguration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Reestructura",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TipoReestructura = c.Int(nullable: false),
                        PlazoOriginal = c.Int(nullable: false),
                        MontoOriginal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CapitalOriginal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InteresOriginal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NuevoPlazo = c.Int(nullable: false),
                        NuevoMonto = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NuevoCapital = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NuevoInteres = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FotoCliente = c.String(nullable: false),
                        AprobacionFolio = c.Boolean(nullable: false),
                        FechaRestructura = c.DateTime(),
                        Created_User_Name = c.String(nullable: false),
                        Modified_User_Name = c.String(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        WarehouseId_FK = c.Int(nullable: false),
                        FolioAutorizacionId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        FolioAutorizacion_Id = c.Int(),
                        Warehouse_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .ForeignKey("dbo.Tb_Cre_FoliosAutorizacion", t => t.FolioAutorizacion_Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.Warehouse_Id)
                .Index(t => t.CreditoId_FK)
                .Index(t => t.FolioAutorizacion_Id)
                .Index(t => t.Warehouse_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Reestructura", "Warehouse_Id", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cre_Reestructura", "FolioAutorizacion_Id", "dbo.Tb_Cre_FoliosAutorizacion");
            DropForeignKey("dbo.Tb_Cre_Reestructura", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_Reestructura", new[] { "Warehouse_Id" });
            DropIndex("dbo.Tb_Cre_Reestructura", new[] { "FolioAutorizacion_Id" });
            DropIndex("dbo.Tb_Cre_Reestructura", new[] { "CreditoId_FK" });
            DropTable("dbo.Tb_Cre_Reestructura");
        }
    }
}
