namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_Precio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Articulo", "PrecioMinimo", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Articulo", "PrecioMaximo", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Articulo", "PrecioListaSugerido", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Articulo", "PrecioListaSugerido");
            DropColumn("dbo.Tb_Cre_Articulo", "PrecioMaximo");
            DropColumn("dbo.Tb_Cre_Articulo", "PrecioMinimo");
        }
    }
}
