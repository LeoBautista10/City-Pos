namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PricesListCustumer_Mayore : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "Mayoreo", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_Customer", "Cat_PriceListId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "Mayoreo", c => c.Boolean(nullable: false));
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_PriceListId_FK");
            AddForeignKey("dbo.Tb_Cat_Customer", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "Cat_PriceListId_FK", "dbo.Tb_Cat_PriceList");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_PriceListId_FK" });
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "Mayoreo");
            DropColumn("dbo.Tb_Cat_Customer", "Cat_PriceListId_FK");
            DropColumn("dbo.Tb_Cat_Customer", "Mayoreo");
        }
    }
}
