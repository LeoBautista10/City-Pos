namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_Company_Sample : DbMigration
    {
        public override void Up()
        {
            AddForeignKey("dbo.Tb_Sam_SampleApplication", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sam_SampleApplication", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
        }
    }
}
