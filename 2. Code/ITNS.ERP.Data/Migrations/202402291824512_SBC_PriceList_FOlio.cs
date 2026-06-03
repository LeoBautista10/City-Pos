namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PriceList_FOlio : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_PriceList", new[] { "Cat_CompanyId_FK", "Code" });
            AddColumn("dbo.Tb_Cat_PriceList", "Folio", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_PriceList", new[] { "Cat_CompanyId_FK", "Folio" }, unique: true);
            DropColumn("dbo.Tb_Cat_PriceList", "Code");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_PriceList", "Code", c => c.String(nullable: false, maxLength: 10));
            DropIndex("dbo.Tb_Cat_PriceList", new[] { "Cat_CompanyId_FK", "Folio" });
            DropColumn("dbo.Tb_Cat_PriceList", "Folio");
            CreateIndex("dbo.Tb_Cat_PriceList", new[] { "Cat_CompanyId_FK", "Code" }, unique: true);
        }
    }
}
