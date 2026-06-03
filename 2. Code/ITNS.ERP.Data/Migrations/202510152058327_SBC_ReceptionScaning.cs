namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ReceptionScaning : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem_DataLabel", "ProductionDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "HandlesScanningAtReception", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "HandlesScanningAtReception");
            DropColumn("dbo.Tb_RE_ReceptionItem_DataLabel", "ProductionDate");
        }
    }
}
