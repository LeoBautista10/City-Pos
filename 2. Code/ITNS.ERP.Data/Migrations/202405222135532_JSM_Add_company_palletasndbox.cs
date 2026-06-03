namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_company_palletasndbox : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "BoxWt", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cat_Company", "PalletWt", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Company", "PalletWt");
            DropColumn("dbo.Tb_Cat_Company", "BoxWt");
        }
    }
}
