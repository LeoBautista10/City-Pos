namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POSReferenceId : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
            AddColumn("dbo.Tb_SA_POS", "ReferenceId", c => c.String(maxLength: 60));
            CreateIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio", "ReferenceId" });
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio", "ReferenceId" });
            DropColumn("dbo.Tb_SA_POS", "ReferenceId");
            CreateIndex("dbo.Tb_SA_POS", new[] { "Cat_CompanyId_FK", "Folio" });
        }
    }
}
