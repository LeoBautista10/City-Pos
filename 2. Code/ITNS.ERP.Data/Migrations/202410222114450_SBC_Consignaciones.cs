namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Consignaciones : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrder", "IsThisPurchaseOnConsignment", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ConsignmentPurchases", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ConsignmentPurchases");
            DropColumn("dbo.Tb_PO_PurchaseOrder", "IsThisPurchaseOnConsignment");
        }
    }
}
