namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreTipoProducto_add_Codigo_Activo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_TipoProducto", "Codigo", c => c.String(nullable: false, maxLength: 25));
            AddColumn("dbo.Tb_Cre_TipoProducto", "Activo", c => c.Boolean(nullable: false));
            AlterColumn("dbo.Tb_Cre_TipoProducto", "Descripcion", c => c.String(nullable: false, maxLength: 255));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_TipoProducto", "Descripcion", c => c.String(nullable: false, maxLength: 100));
            DropColumn("dbo.Tb_Cre_TipoProducto", "Activo");
            DropColumn("dbo.Tb_Cre_TipoProducto", "Codigo");
        }
    }
}
