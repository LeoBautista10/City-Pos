namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class boxCutPosCompany : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumBoxCutVal", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "MinimBoxCutVal", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MinimBoxCutVal");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "MaximumBoxCutVal");
        }
    }
}
