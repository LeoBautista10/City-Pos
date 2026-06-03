namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ExtraField_Asset : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "ExtraField5", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Assets", "ExtraField5");
        }
    }
}
