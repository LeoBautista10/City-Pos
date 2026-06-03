namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGPlaneacion_Close_Opcional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Pln_PlanningHead", "Close", c => c.Boolean());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Pln_PlanningHead", "Close", c => c.Boolean(nullable: false));
        }
    }
}
