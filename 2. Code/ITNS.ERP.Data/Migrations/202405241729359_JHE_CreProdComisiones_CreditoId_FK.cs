namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreProdComisiones_CreditoId_FK : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ProdComisiones", new[] { "CreditoId_FK" });
            DropColumn("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_ProdComisiones", "CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
    }
}
