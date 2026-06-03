namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_BIT_SEGURO_POS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "RequireInsurance", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POS", "RequireInsurance");
        }
    }
}
