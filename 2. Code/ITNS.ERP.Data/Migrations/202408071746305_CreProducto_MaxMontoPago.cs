namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreProducto_MaxMontoPago : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Producto", "MaxMontoPago", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Producto", "MaxMontoPago");
        }
    }
}
