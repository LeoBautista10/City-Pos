namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_MaxItem_autosave_posConfig : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumItemAutoSave", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumItemAutoSave");
        }
    }
}
