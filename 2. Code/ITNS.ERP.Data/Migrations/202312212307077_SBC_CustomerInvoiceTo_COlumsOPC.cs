namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CustomerInvoiceTo_COlumsOPC : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_CustomerBillTo", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "LegalName", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "Cat_CityId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "Street", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "Colony", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "PostalCode", c => c.String(maxLength: 10));
            CreateIndex("dbo.Tb_Cat_CustomerBillTo", "Cat_CityId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_CustomerBillTo", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "PostalCode", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "Colony", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "Street", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "Cat_CityId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_CustomerBillTo", "LegalName", c => c.String(nullable: false, maxLength: 300));
            CreateIndex("dbo.Tb_Cat_CustomerBillTo", "Cat_CityId_FK");
        }
    }
}
