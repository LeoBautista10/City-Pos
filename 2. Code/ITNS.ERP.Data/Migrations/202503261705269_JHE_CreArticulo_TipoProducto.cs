namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_TipoProducto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Articulo", "TipoProductoId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_Articulo", "TipoProductoId_FK");
            AddForeignKey("dbo.Tb_Cre_Articulo", "TipoProductoId_FK", "dbo.Tb_Cre_TipoProducto", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_Articulo", "TipoProductoId_FK", "dbo.Tb_Cre_TipoProducto");
            DropIndex("dbo.Tb_Cre_Articulo", new[] { "TipoProductoId_FK" });
            DropColumn("dbo.Tb_Cre_Articulo", "TipoProductoId_FK");
        }
    }
}
