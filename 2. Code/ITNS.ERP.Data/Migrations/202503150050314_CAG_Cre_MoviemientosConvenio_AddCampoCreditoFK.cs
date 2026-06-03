namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_MoviemientosConvenio_AddCampoCreditoFK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_CreditoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_MovimientosCapitalConvenio", new[] { "Cre_CreditoId_FK" });
            DropColumn("dbo.Tb_Cre_MovimientosCapitalConvenio", "Cre_CreditoId_FK");
        }
    }
}
