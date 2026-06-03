namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Drop_column_Areas_FK_tb_kpis_parameters : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", c => c.Int());
        }
    }
}
