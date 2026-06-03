namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InternaCarrieProvide : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Carrier", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Provider", "InterCarrier", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Provider", "InterCarrier");
            DropColumn("dbo.Tb_Cat_Provider", "Carrier");
        }
    }
}
