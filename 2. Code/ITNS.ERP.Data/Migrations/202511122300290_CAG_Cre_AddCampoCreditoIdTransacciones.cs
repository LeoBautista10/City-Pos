namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddCampoCreditoIdTransacciones : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ConektaEfectivoTransacciones", "CreditoId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cre_ConektaEfectivoReferencias", "BBVAConvenio", c => c.String(maxLength: 20));
            CreateIndex("dbo.Tb_Cre_ConektaEfectivoTransacciones", "CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_ConektaEfectivoTransacciones", "CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ConektaEfectivoTransacciones", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_ConektaEfectivoTransacciones", new[] { "CreditoId_FK" });
            AlterColumn("dbo.Tb_Cre_ConektaEfectivoReferencias", "BBVAConvenio", c => c.String(nullable: false, maxLength: 20));
            DropColumn("dbo.Tb_Cre_ConektaEfectivoTransacciones", "CreditoId_FK");
        }
    }
}
