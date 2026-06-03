namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_CandadoAsignado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Articulo", "CandadoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_Articulo", "CandadoId_FK");
            AddForeignKey("dbo.Tb_Cre_Articulo", "CandadoId_FK", "dbo.Tb_Cre_Candado", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Articulo", "CandadoId_FK", "dbo.Tb_Cre_Candado");
            DropIndex("dbo.Tb_Cre_Articulo", new[] { "CandadoId_FK" });
            DropColumn("dbo.Tb_Cre_Articulo", "CandadoId_FK");
        }
    }
}
