namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_SA_POS_Credito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_SA_POS_Credito",
                c => new
                    {
                        CreditoId = c.Int(nullable: false),
                        SA_POSId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.CreditoId, t.SA_POSId })
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId)
                .ForeignKey("dbo.Tb_SA_POS", t => t.SA_POSId)
                .Index(t => t.CreditoId)
                .Index(t => t.SA_POSId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_SA_POS_Credito", "SA_POSId", "dbo.Tb_SA_POS");
            DropForeignKey("dbo.Tb_Cre_SA_POS_Credito", "CreditoId", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_SA_POS_Credito", new[] { "SA_POSId" });
            DropIndex("dbo.Tb_Cre_SA_POS_Credito", new[] { "CreditoId" });
            DropTable("dbo.Tb_Cre_SA_POS_Credito");
        }
    }
}
