namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_AssetsFileIsDown : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_AssetsFile", "IsDown", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_AssetsFile", "IsDown");
        }
    }
}
