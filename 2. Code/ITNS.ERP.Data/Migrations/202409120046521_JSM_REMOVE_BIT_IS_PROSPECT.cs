namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_REMOVE_BIT_IS_PROSPECT : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "Code", "IsProspect" });
            CreateIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "Code", "TypeCustomer" }, unique: true);
            DropColumn("dbo.Tb_Cat_Customer", "IsProspect");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Customer", "IsProspect", c => c.Boolean(nullable: false));
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "Code", "TypeCustomer" });
            CreateIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CompanyId_FK", "Code", "IsProspect" }, unique: true);
        }
    }
}
