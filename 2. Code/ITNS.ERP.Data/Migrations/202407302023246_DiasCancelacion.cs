namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DiasCancelacion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Producto", "DiasCancelacion", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Producto", "DiasCancelacion");
        }
    }
}
