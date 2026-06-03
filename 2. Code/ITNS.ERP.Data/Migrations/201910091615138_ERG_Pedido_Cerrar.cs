namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERG_Pedido_Cerrar : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "Close", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Sale", "Close");
        }
    }
}
