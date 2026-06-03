namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRNewLength_RFC_ProviderTo25 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_CompanyId_FK", "RFC" });
            AlterColumn("dbo.Tb_Cat_Provider", "RFC", c => c.String(nullable: false, maxLength: 25));
            CreateIndex("dbo.Tb_Cat_Provider", new[] { "Cat_CompanyId_FK", "RFC" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_CompanyId_FK", "RFC" });
            AlterColumn("dbo.Tb_Cat_Provider", "RFC", c => c.String(nullable: false, maxLength: 14));
            CreateIndex("dbo.Tb_Cat_Provider", new[] { "Cat_CompanyId_FK", "RFC" }, unique: true);
        }
    }
}
