namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_FK_COMPUESTARetailCustomerTags : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Tag" });
            CreateIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Tag", "IsTelcel" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Tag", "IsTelcel" });
            CreateIndex("dbo.Tb_Cat_RetailCustomerTags", "Tag", unique: true);
        }
    }
}
