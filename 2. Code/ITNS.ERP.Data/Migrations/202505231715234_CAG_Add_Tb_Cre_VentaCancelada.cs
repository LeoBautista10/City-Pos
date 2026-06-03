namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Add_Tb_Cre_VentaCancelada : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_VentaCancelada",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreditoId_FK = c.Int(nullable: false),
                        Marca = c.String(maxLength: 50),
                        Modelo = c.String(maxLength: 50),
                        IMEI = c.String(nullable: false, maxLength: 50),
                        WarehouseId_FK = c.Int(nullable: false),
                        VendedorId_FK = c.Int(nullable: false),
                        CausaCancelacion = c.String(nullable: false, maxLength: 500),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.VendedorId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WarehouseId_FK)
                .Index(t => t.CreditoId_FK)
                .Index(t => t.WarehouseId_FK)
                .Index(t => t.VendedorId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_VentaCancelada", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cre_VentaCancelada", "VendedorId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cre_VentaCancelada", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_VentaCancelada", new[] { "VendedorId_FK" });
            DropIndex("dbo.Tb_Cre_VentaCancelada", new[] { "WarehouseId_FK" });
            DropIndex("dbo.Tb_Cre_VentaCancelada", new[] { "CreditoId_FK" });
            DropTable("dbo.Tb_Cre_VentaCancelada");
        }
    }
}
