namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProductoCreditoDiasDevolucion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Producto", "DiasDevolucion", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Producto", "DiasDevolucion");
        }
    }
}
