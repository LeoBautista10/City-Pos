namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CirculoCredito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoConfig",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 50),
                        Valor = c.String(nullable: false, maxLength: 100),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoLog",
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
            
            CreateTable(
                "dbo.Tb_Cre_CirculoCreditoTransacciones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tipo = c.Int(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Referencia1 = c.String(maxLength: 100),
                        Referencia2 = c.String(maxLength: 100),
                        Referencia3 = c.String(maxLength: 100),
                        Referencia4 = c.String(maxLength: 100),
                        Exitoso = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_CirculoCreditoTransacciones");
            DropTable("dbo.Tb_Cre_CirculoCreditoLog");
            DropTable("dbo.Tb_Cre_CirculoCreditoConfig");
        }
    }
}
