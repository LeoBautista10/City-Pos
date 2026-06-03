namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IndexSA_ConfigCompany : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "IndexSA_M", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "IndexSA_StatusId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "IndexSA_StatusId");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "IndexSA_M");
        }
    }
}
