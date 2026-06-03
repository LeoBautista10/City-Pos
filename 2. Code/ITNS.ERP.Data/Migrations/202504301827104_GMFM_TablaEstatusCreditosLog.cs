namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_TablaEstatusCreditosLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_EstatusCreditoLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EstatusCredito = c.Int(nullable: false),
                        FechaVencim = c.DateTime(),
                        Info = c.String(nullable: false),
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
            DropForeignKey("dbo.Tb_Cre_EstatusCreditoLog", "Cre_CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_EstatusCreditoLog", new[] { "Cre_CreditoId_FK" });
            DropTable("dbo.Tb_Cre_EstatusCreditoLog");
        }
    }
}
