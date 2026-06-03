namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_pickingList_Scaning : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem", "SurplusQuantity", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ReceptionWithSurplusesPercentage", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "HandlesScanningAtPickingList", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "HandlesScanningAtPickingList");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ReceptionWithSurplusesPercentage");
            DropColumn("dbo.Tb_RE_ReceptionItem", "SurplusQuantity");
        }
    }
}
