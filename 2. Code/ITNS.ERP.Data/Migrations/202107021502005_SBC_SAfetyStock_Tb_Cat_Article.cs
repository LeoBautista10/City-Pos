namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SAfetyStock_Tb_Cat_Article : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "SafetyStock", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Article", "SafetyStock_Value", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Article", "SafetyStock_Value");
            DropColumn("dbo.Tb_Cat_Article", "SafetyStock");
        }
    }
}
