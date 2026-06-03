namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGCompania_Clase_Poliza : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "PolicyClass", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Company", "Active", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Company", "Active", c => c.Boolean());
            DropColumn("dbo.Tb_Cat_Company", "PolicyClass");
        }
    }
}
