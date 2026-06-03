namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_SA_POSHitBalance_QuantityItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSHitBalance", "QuantityItems", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSHitBalance", "QuantityItems");
        }
    }
}
