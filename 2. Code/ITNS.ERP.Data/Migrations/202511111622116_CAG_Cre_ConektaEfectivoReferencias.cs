namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_ConektaEfectivoReferencias : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ConektaEfectivoReferencias",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CreditoId_FK = c.Int(nullable: false),
                        Referencia = c.String(nullable: false, maxLength: 100),
                        FechaVencim = c.DateTime(nullable: false),
                        CustomerId = c.String(nullable: false),
                        Activa = c.Boolean(nullable: false),
                        BBVAConvenio = c.String(nullable: false, maxLength: 20),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConektaEfectivoReferencias", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ConektaEfectivoReferencias", new[] { "CreditoId_FK" });
            DropTable("dbo.Tb_Cre_ConektaEfectivoReferencias");
        }
    }
}
