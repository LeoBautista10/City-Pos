namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_UNiqueTag : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Tag" });
            CreateIndex("dbo.Tb_Cat_RetailCustomerTags", "Tag", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_RetailCustomerTags", new[] { "Tag" });
            CreateIndex("dbo.Tb_Cat_RetailCustomerTags", "Tag");
        }
    }
}
