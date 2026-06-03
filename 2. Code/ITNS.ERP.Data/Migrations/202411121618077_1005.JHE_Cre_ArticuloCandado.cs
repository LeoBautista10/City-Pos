namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _1005JHE_Cre_ArticuloCandado : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Articulo_Candado",
                c => new
                    {
                        ArticuloId = c.Int(nullable: false),
                        CandadoId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.ArticuloId, t.CandadoId })
                .ForeignKey("dbo.Tb_Cre_Articulo", t => t.ArticuloId)
                .ForeignKey("dbo.Tb_Cre_Candado", t => t.CandadoId)
                .Index(t => t.ArticuloId)
                .Index(t => t.CandadoId);
            
            AddColumn("dbo.Tb_Cre_Articulo", "ArticuloCandado_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Articulo_Candado", "CandadoId", "dbo.Tb_Cre_Candado");
            DropForeignKey("dbo.Tb_Cre_Articulo_Candado", "ArticuloId", "dbo.Tb_Cre_Articulo");
            DropIndex("dbo.Tb_Cre_Articulo_Candado", new[] { "CandadoId" });
            DropIndex("dbo.Tb_Cre_Articulo_Candado", new[] { "ArticuloId" });
            DropColumn("dbo.Tb_Cre_Articulo", "ArticuloCandado_FK");
            DropTable("dbo.Tb_Cre_Articulo_Candado");
        }
    }
}
