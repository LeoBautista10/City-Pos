namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_add_CreProductoId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Articulo", "CreProductoId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Articulo", "CreProductoId_FK");
        }
    }
}
