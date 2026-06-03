namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TB_KPIS_Parameter_add_Column_cloed : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_KPIS_Parameters", "Closed", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_KPIS_Parameters", "Closed");
        }
    }
}
