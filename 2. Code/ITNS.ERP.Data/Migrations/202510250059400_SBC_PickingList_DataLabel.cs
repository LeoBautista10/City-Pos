namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PickingList_DataLabel : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingItem_DataLabel", "ProductionDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_PiL_PickingItem_DataLabel", "ValueLabel", c => c.String(nullable: false, maxLength: 60));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "PickingListWithSurplusesPercentage", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "PickingListWithSurplusesPercentage");
            DropColumn("dbo.Tb_PiL_PickingItem_DataLabel", "ValueLabel");
            DropColumn("dbo.Tb_PiL_PickingItem_DataLabel", "ProductionDate");
        }
    }
}
