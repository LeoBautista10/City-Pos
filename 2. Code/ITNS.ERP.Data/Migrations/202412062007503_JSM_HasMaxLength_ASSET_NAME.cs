namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_HasMaxLength_ASSET_NAME : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Assets", "Name", c => c.String(nullable: false, maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Assets", "Name", c => c.String(nullable: false, maxLength: 120));
        }
    }
}
