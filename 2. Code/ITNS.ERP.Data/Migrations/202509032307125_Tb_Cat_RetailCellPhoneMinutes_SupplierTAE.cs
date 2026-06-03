namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tb_Cat_RetailCellPhoneMinutes_SupplierTAE : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "SupplierTAE", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "SupplierTAE");
        }
    }
}
