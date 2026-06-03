namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_SA_POSItemsLot_Add_SpecificCost : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSItemsLot", "SpecificCost", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSItemsLot", "SpecificCost");
        }
    }
}
