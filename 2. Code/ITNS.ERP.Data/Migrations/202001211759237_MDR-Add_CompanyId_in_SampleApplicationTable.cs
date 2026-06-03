namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRAdd_CompanyId_in_SampleApplicationTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sam_SampleApplication", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sam_SampleApplication", new[] { "Cat_CompanyId_FK", "Folio" });
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sam_SampleApplication", new[] { "Cat_CompanyId_FK", "Folio" });
            DropColumn("dbo.Tb_Sam_SampleApplication", "Cat_CompanyId_FK");
        }
    }
}
