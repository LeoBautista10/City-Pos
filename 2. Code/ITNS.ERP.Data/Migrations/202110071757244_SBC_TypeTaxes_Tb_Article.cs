namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TypeTaxes_Tb_Article : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "Sys_TypeTaxeId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Article", "Sys_TypeTaxeId_FK");
            AddForeignKey("dbo.Tb_Cat_Article", "Sys_TypeTaxeId_FK", "dbo.Tb_Sys_ItemTypeTaxes", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Article", "Sys_TypeTaxeId_FK", "dbo.Tb_Sys_ItemTypeTaxes");
            DropIndex("dbo.Tb_Cat_Article", new[] { "Sys_TypeTaxeId_FK" });
            DropColumn("dbo.Tb_Cat_Article", "Sys_TypeTaxeId_FK");
        }
    }
}
