namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AddColumn_UnitCost_Tb_trasnmformationMaterielsItems : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_TransformationMaterialItem", "UnitCost", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_TransformationMaterialItem", "UnitCost");
        }
    }
}
