namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CompanySystemAlteration_change : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "BoxWt", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "PalletWt", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_Cat_Company", "BoxWt");
            DropColumn("dbo.Tb_Cat_Company", "PalletWt");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Company", "PalletWt", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_Company", "BoxWt", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "PalletWt");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "BoxWt");
        }
    }
}
