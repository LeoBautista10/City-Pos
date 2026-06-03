namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TMA_AceptAllQtyMIn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "TMA_AceptAll_MinQty", c => c.Int(nullable: false,defaultValue:50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "TMA_AceptAll_MinQty");
        }
    }
}
