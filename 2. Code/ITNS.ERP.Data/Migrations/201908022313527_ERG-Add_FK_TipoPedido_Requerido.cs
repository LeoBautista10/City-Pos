namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGAdd_FK_TipoPedido_Requerido : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_SA_Sale", new[] { "Sys_TypeSAleId_FK" });
            AlterColumn("dbo.Tb_SA_Sale", "Sys_TypeSaleId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_SA_Sale", "Sys_TypeSaleId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_Sale", new[] { "Sys_TypeSaleId_FK" });
            AlterColumn("dbo.Tb_SA_Sale", "Sys_TypeSaleId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_Sale", "Sys_TypeSAleId_FK");
        }
    }
}
