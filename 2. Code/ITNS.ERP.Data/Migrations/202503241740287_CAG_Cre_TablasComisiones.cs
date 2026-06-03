namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_TablasComisiones : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ConvenioComisionTransacciones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        Cre_SocioId_FK = c.Int(nullable: false),
                        WarehouseId_FK = c.Int(nullable: false),
                        Cre_CreditoId_FK = c.Int(),
                        TipoOperacion = c.Int(nullable: false),
                        EntidadDestino = c.Int(nullable: false),
                        TipoEvento = c.Int(nullable: false),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        TipoMonto = c.Int(nullable: false),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 6),
                        MontoOperado = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Conciliado = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Cre_CreditoId_FK)
                .ForeignKey("dbo.Tb_Cre_Socio", t => t.Cre_SocioId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WarehouseId_FK)
                .Index(t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_SocioId_FK)
                .Index(t => t.WarehouseId_FK)
                .Index(t => t.Cre_CreditoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_ConvenioComisionConfig",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        TipoOperacion = c.Int(nullable: false),
                        TipoEvento = c.Int(nullable: false),
                        Descripcion = c.String(nullable: false, maxLength: 100),
                        TipoMonto = c.Int(nullable: false),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 6),
                        Activo = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_ConvenioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionConfig", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "Cre_SocioId_FK", "dbo.Tb_Cre_Socio");
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "Cre_CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_ConvenioComisionTransacciones", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_ConvenioComisionConfig", new[] { "Cre_ConvenioId_FK" });
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "Cre_CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "WarehouseId_FK" });
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "Cre_SocioId_FK" });
            DropIndex("dbo.Tb_Cre_ConvenioComisionTransacciones", new[] { "Cre_ConvenioId_FK" });
            DropTable("dbo.Tb_Cre_ConvenioComisionConfig");
            DropTable("dbo.Tb_Cre_ConvenioComisionTransacciones");
        }
    }
}
