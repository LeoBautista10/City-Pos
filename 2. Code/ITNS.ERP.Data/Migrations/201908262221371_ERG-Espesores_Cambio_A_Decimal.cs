namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGEspesores_Cambio_A_Decimal : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_Thicknesses_ConstantsForChart", "Constants", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_WHS_Warehouse_Thicknesses_ConstantsForChart", "Constants", c => c.Int(nullable: false));
        }
    }
}
