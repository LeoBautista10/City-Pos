namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALConfiguracion_Factoraje_Cliente : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "Factoring", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Customer", "Factoring");
        }
    }
}
