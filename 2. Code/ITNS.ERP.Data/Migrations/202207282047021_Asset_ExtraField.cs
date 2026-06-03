namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Asset_ExtraField : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "ExtraField1", c => c.String());
            AddColumn("dbo.Tb_Assets", "ExtraField2", c => c.String());
            AddColumn("dbo.Tb_Assets", "ExtraField3", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Assets", "ExtraField3");
            DropColumn("dbo.Tb_Assets", "ExtraField2");
            DropColumn("dbo.Tb_Assets", "ExtraField1");
        }
    }
}
