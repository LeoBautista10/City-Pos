namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGVentaProyecto_Indice : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale_ProjectGroupItem", "Index", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Sale_ProjectGroupItem", "Index");
        }
    }
}
