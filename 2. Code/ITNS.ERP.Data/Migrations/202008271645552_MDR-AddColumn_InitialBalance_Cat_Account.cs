namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAddColumn_InitialBalance_Cat_Account : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Account", "InitialBalance", c => c.Decimal(precision: 18, scale: 4));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Account", "InitialBalance");
        }
    }
}
