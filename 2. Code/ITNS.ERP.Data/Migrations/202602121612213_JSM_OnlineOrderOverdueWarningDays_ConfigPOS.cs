namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_OnlineOrderOverdueWarningDays_ConfigPOS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "OnlineOrderOverdueWarningDays", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "OnlineOrderOverdueWarningDays");
        }
    }
}
