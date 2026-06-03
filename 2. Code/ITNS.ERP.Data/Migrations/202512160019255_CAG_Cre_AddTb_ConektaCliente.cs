namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTb_ConektaCliente : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ConektaCliente",
                c => new
                    {
                        Id = c.Int(nullable: false),
                        CustomerId = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Cliente", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.Tb_Cre_ConektaClienteTarjetas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ConektaClienteId_FK = c.Int(nullable: false),
                        PaymentSourceId = c.String(nullable: false, maxLength: 100),
                        Ultimos4 = c.String(nullable: false, maxLength: 20),
                        Bin = c.String(nullable: false, maxLength: 20),
                        TipoTarjeta = c.Int(nullable: false),
                        MesExpiracion = c.Int(nullable: false),
                        AnioExpiracion = c.Int(nullable: false),
                        MarcaTarjeta = c.String(nullable: false, maxLength: 100),
                        Domiciliada = c.Boolean(nullable: false),
                        FechaCancelacion = c.DateTime(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_ConektaCliente", t => t.ConektaClienteId_FK)
                .Index(t => t.ConektaClienteId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConektaClienteTarjetas", "ConektaClienteId_FK", "dbo.Tb_Cre_ConektaCliente");
            DropForeignKey("dbo.Tb_Cre_ConektaCliente", "Id", "dbo.Tb_Cre_Cliente");
            DropIndex("dbo.Tb_Cre_ConektaClienteTarjetas", new[] { "ConektaClienteId_FK" });
            DropIndex("dbo.Tb_Cre_ConektaCliente", new[] { "Id" });
            DropTable("dbo.Tb_Cre_ConektaClienteTarjetas");
            DropTable("dbo.Tb_Cre_ConektaCliente");
        }
    }
}
