namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_PercentageUnitCost_TB_conversionMatreials : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TransformationMaterialItem", "PercentageUnitCost", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_TransformationMaterialItem", "PercentageUnitCost");
        }
    }
}
