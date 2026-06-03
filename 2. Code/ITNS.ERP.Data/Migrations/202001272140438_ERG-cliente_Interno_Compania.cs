namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGcliente_Interno_Compania : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "InternalCustomerCompany", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "InternalOrder", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "InternalOrder");
            DropColumn("dbo.Tb_Cat_Customer", "InternalCustomerCompany");
        }
    }
}
