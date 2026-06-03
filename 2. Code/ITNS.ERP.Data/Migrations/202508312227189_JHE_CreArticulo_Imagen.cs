namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_Imagen : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Articulo", "Imagen", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Articulo", "Imagen");
        }
    }
}
