namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_ConektaTarjetaRefenciaSPEI : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Cre_ConektaTarjetaReferencias",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreditoId_FK = c.Int(nullable: false),
                        Referencia = c.String(),
                        FechaVencim = c.DateTime(nullable: false),
                        CustomerId = c.String(),
                        Activa = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                        Credito_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Credito_Id)
                .Index(t => t.Credito_Id);
            
            AddColumn("dbo.Tb_Cre_ConektaTarjetaTransacciones", "CreditoId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cre_ConektaTarjetaTransacciones", "Monto", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_Cre_ConektaTarjetaTransacciones", "CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_ConektaTarjetaTransacciones", "CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConektaTarjetaTransacciones", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropForeignKey("dbo.Cre_ConektaTarjetaReferencias", "Credito_Id", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ConektaTarjetaTransacciones", new[] { "CreditoId_FK" });
            DropIndex("dbo.Cre_ConektaTarjetaReferencias", new[] { "Credito_Id" });
            DropColumn("dbo.Tb_Cre_ConektaTarjetaTransacciones", "Monto");
            DropColumn("dbo.Tb_Cre_ConektaTarjetaTransacciones", "CreditoId_FK");
            DropTable("dbo.Cre_ConektaTarjetaReferencias");
        }
    }
}
