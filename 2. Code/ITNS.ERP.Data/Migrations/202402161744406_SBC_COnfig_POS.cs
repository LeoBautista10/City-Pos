namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_COnfig_POS : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Tb_Cat_CompanyConfigPOS");
            AddPrimaryKey("dbo.Tb_Cat_CompanyConfigPOS", "Cat_CompanyId_FK");
            DropColumn("dbo.Tb_Cat_CompanyConfigPOS", "Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_CompanyConfigPOS", "Id", c => c.Int(nullable: false, identity: true));
            DropPrimaryKey("dbo.Tb_Cat_CompanyConfigPOS");
            AddPrimaryKey("dbo.Tb_Cat_CompanyConfigPOS", "Id");
        }
    }
}
