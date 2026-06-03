namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticulo_Codigo_HasMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Articulo", "Codigo", c => c.String(nullable: false, maxLength: 25));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Articulo", "Codigo", c => c.String(nullable: false, maxLength: 15));
        }
    }
}
