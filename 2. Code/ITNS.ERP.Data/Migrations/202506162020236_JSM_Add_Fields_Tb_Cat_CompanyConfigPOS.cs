namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Fields_Tb_Cat_CompanyConfigPOS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "Label_Sale", c => c.String());
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "IsPrice_Fijo", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "IsPrice_Fijo");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "Label_Sale");
        }
    }
}
