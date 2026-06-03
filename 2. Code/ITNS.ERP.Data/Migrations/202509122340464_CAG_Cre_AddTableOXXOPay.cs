namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTableOXXOPay : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_OXXOPayReferencias",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreditoId_FK = c.Int(nullable: false),
                        Referencia = c.String(nullable: false, maxLength: 100),
                        FechaVencim = c.DateTime(nullable: false),
                        OxxoPayCustomerId = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_OXXOPayTransacciones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tipo = c.Int(nullable: false),
                        CreditoId_FK = c.Int(),
                        Referencia1 = c.String(maxLength: 100),
                        Referencia2 = c.String(maxLength: 100),
                        Referencia3 = c.String(maxLength: 100),
                        Referencia4 = c.String(maxLength: 100),
                        Monto = c.Decimal(precision: 18, scale: 6),
                        Estatus = c.Int(nullable: false),
                        Activo = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
            CreateTable(
                "dbo.Tb_Cre_OXXOPayConfig",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 50),
                        Valor = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_OXXOPayLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Info = c.String(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_OXXOPayTransacciones", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Tb_Cre_OXXOPayReferencias", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_OXXOPayTransacciones", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_OXXOPayReferencias", new[] { "CreditoId_FK" });
            DropTable("dbo.Tb_Cre_OXXOPayLog");
            DropTable("dbo.Tb_Cre_OXXOPayConfig");
            DropTable("dbo.Tb_Cre_OXXOPayTransacciones");
            DropTable("dbo.Tb_Cre_OXXOPayReferencias");
        }
    }
}
