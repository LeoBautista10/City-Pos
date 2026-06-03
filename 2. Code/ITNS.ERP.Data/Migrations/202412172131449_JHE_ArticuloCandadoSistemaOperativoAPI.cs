namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_ArticuloCandadoSistemaOperativoAPI : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Candado", "API", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cre_Candado", "Vinculacion", c => c.Int());
            AddColumn("dbo.Tb_Cre_Articulo", "SistemaOperativo", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Articulo", "SistemaOperativo");
            DropColumn("dbo.Tb_Cre_Candado", "Vinculacion");
            DropColumn("dbo.Tb_Cre_Candado", "API");
        }
    }
}
