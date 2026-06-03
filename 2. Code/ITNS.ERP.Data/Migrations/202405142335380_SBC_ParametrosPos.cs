namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ParametrosPos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumDaysCancel", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumDaysReturn", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumDaysReturn");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumDaysCancel");
        }
    }
}
