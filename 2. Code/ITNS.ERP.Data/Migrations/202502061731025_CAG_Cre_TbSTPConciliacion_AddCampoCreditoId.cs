namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_TbSTPConciliacion_AddCampoCreditoId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_STPConciliacion", "CreditoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_STPConciliacion", "CreditoId_FK");
            AddForeignKey("dbo.Tb_Cre_STPConciliacion", "CreditoId_FK", "dbo.Tb_Cre_Credito", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_STPConciliacion", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_STPConciliacion", new[] { "CreditoId_FK" });
            DropColumn("dbo.Tb_Cre_STPConciliacion", "CreditoId_FK");
        }
    }
}
