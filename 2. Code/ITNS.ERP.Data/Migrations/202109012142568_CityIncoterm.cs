namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CityIncoterm : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "Cat_CityId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PO_PurchaseOrder", "Cat_CityId_FK");
            AddForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PO_PurchaseOrder", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_PO_PurchaseOrder", new[] { "Cat_CityId_FK" });
            DropColumn("dbo.Tb_PO_PurchaseOrder", "Cat_CityId_FK");
        }
    }
}
