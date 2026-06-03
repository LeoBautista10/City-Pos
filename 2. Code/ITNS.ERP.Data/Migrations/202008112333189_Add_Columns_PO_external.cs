namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Columns_PO_external : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "ContractDate", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "BookingsTrafficDepartment", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchasescPrintSymb", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchaseIncotermCode", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "DealCardLine", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "CasesLoaded", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "NetWeightLoaded", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "NetWeightLoadedUnit", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchasePrice", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchasePriceUnit", c => c.String(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchaseQuantity", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchaseQuantityUnit", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "CSVPathFile", c => c.String());
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "Importation");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "Truck");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "Seller");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "Seller", c => c.String(nullable: false, maxLength: 120));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "Truck", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PO_PurchaseOrderExternal", "Importation", c => c.Boolean(nullable: false));
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "CSVPathFile");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchaseQuantityUnit");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchaseQuantity");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchasePriceUnit");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchasePrice");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "NetWeightLoadedUnit");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "NetWeightLoaded");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "CasesLoaded");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "DealCardLine");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchaseIncotermCode");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "PurchasescPrintSymb");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "BookingsTrafficDepartment");
            DropColumn("dbo.Tb_PO_PurchaseOrderExternal", "ContractDate");
        }
    }
}
