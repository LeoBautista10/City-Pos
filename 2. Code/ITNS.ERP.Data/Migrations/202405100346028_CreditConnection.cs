namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreditConnection : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cre_ConektaConfigConfiguration", newName: "Tb_Cre_ConektaConfig");
            CreateTable(
                "dbo.Tb_Cre_BuroCreditoConfig",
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
                "dbo.Tb_Cre_BuroCreditoLog",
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
                "dbo.Tb_Cre_BuroCreditoTransacciones",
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
            
            CreateTable(
                "dbo.Tb_Cre_ConektaLog",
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
                "dbo.Tb_Cre_STPConfig",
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
                "dbo.Tb_Cre_STPLog",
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
                "dbo.Tb_Cre_STPTransacciones",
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
            
            AddColumn("dbo.Tb_Cre_Cliente", "NumeroExterior", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "NumeroInterior", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "CalleReferencia", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "CodigoPostal", c => c.String());
            AddColumn("dbo.Tb_Cre_Cliente", "Cat_CityId_FK", c => c.Int());
            AddColumn("dbo.CreOrdenDePagoes", "Estatus", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cre_Cliente", "Nombre", c => c.String(nullable: false, maxLength: 150));
            AlterColumn("dbo.Tb_Cre_Cliente", "ApPaterno", c => c.String(nullable: false, maxLength: 150));
            AlterColumn("dbo.Tb_Cre_Cliente", "ApMaterno", c => c.String(nullable: false, maxLength: 150));
            CreateIndex("dbo.Tb_Cre_Cliente", "Cat_CityId_FK");
            AddForeignKey("dbo.Tb_Cre_Cliente", "Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Cliente", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cre_Cliente", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cre_Cliente", "ApMaterno", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AlterColumn("dbo.Tb_Cre_Cliente", "ApPaterno", c => c.String(nullable: false, maxLength: 500));
            AlterColumn("dbo.Tb_Cre_Cliente", "Nombre", c => c.String(nullable: false, maxLength: 100));
            DropColumn("dbo.CreOrdenDePagoes", "Estatus");
            DropColumn("dbo.Tb_Cre_Cliente", "Cat_CityId_FK");
            DropColumn("dbo.Tb_Cre_Cliente", "CodigoPostal");
            DropColumn("dbo.Tb_Cre_Cliente", "CalleReferencia");
            DropColumn("dbo.Tb_Cre_Cliente", "NumeroInterior");
            DropColumn("dbo.Tb_Cre_Cliente", "NumeroExterior");
            DropTable("dbo.Tb_Cre_STPTransacciones");
            DropTable("dbo.Tb_Cre_STPLog");
            DropTable("dbo.Tb_Cre_STPConfig");
            DropTable("dbo.Tb_Cre_ConektaLog");
            DropTable("dbo.Tb_Cre_BuroCreditoTransacciones");
            DropTable("dbo.Tb_Cre_BuroCreditoLog");
            DropTable("dbo.Tb_Cre_BuroCreditoConfig");
            RenameTable(name: "dbo.Tb_Cre_ConektaConfig", newName: "Tb_Cre_ConektaConfigConfiguration");
        }
    }
}
