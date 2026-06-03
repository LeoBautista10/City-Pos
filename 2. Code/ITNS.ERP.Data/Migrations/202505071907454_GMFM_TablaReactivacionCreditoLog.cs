namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_TablaReactivacionCreditoLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ReactivacionCreditoLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaUltimoPago = c.DateTime(),
                        FechaSiguente = c.DateTime(nullable: false),
                        MontoTotalCapital = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MontoTotalInteres = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MontoTotalPagado = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Cre_CreditoId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.Cre_CreditoId_FK)
                .Index(t => t.Cre_CreditoId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ReactivacionCreditoLog", "Cre_CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ReactivacionCreditoLog", new[] { "Cre_CreditoId_FK" });
            DropTable("dbo.Tb_Cre_ReactivacionCreditoLog");
        }
    }
}
