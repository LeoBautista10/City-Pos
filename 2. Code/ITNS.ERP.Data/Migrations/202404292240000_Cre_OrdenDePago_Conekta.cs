namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Cre_OrdenDePago_Conekta : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CreOrdenDePagoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CanalPago = c.Int(nullable: false),
                        NumeroOrden = c.String(),
                        Referencia = c.String(),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FechaVencim = c.DateTime(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Credito_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Credito_Id)
                .Index(t => t.Credito_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CreOrdenDePagoes", "Credito_Id", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.CreOrdenDePagoes", new[] { "Credito_Id" });
            DropTable("dbo.CreOrdenDePagoes");
        }
    }
}
