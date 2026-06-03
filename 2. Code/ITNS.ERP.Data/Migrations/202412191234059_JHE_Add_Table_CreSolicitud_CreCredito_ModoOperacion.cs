namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_Add_Table_CreSolicitud_CreCredito_ModoOperacion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Solicitud",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClienteId_FK = c.Int(nullable: false),
                        ProductoId_FK = c.Int(nullable: false),
                        EvaluacionHistoricoId_FK = c.Int(nullable: false),
                        CreditoId_FK = c.Int(),
                        WarehouseId_FK = c.Int(nullable: false),
                        CompanyId_FK = c.Int(nullable: false),
                        VendedorId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Credito_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.ClienteId_FK)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_FK)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Credito_Id)
                .ForeignKey("dbo.Tb_Cre_EvaluacionHistorico", t => t.EvaluacionHistoricoId_FK)
                .ForeignKey("dbo.Tb_Cre_Producto", t => t.ProductoId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.VendedorId_FK)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.WarehouseId_FK)
                .Index(t => t.ClienteId_FK)
                .Index(t => t.ProductoId_FK)
                .Index(t => t.EvaluacionHistoricoId_FK)
                .Index(t => t.WarehouseId_FK)
                .Index(t => t.CompanyId_FK)
                .Index(t => t.VendedorId_FK)
                .Index(t => t.Credito_Id);
            
            AddColumn("dbo.Tb_Cre_Credito", "ModoOperacion", c => c.Int());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Solicitud", "WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropForeignKey("dbo.Tb_Cre_Solicitud", "VendedorId_FK", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cre_Solicitud", "ProductoId_FK", "dbo.Tb_Cre_Producto");
            DropForeignKey("dbo.Tb_Cre_Solicitud", "EvaluacionHistoricoId_FK", "dbo.Tb_Cre_EvaluacionHistorico");
            DropForeignKey("dbo.Tb_Cre_Solicitud", "Credito_Id", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_Solicitud", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropForeignKey("dbo.Tb_Cre_Solicitud", "ClienteId_FK", "dbo.Tb_Cre_Cliente");
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "Credito_Id" });
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "VendedorId_FK" });
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "CompanyId_FK" });
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "WarehouseId_FK" });
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "EvaluacionHistoricoId_FK" });
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "ProductoId_FK" });
            DropIndex("dbo.Tb_Cre_Solicitud", new[] { "ClienteId_FK" });
            DropColumn("dbo.Tb_Cre_Credito", "ModoOperacion");
            DropTable("dbo.Tb_Cre_Solicitud");
        }
    }
}
