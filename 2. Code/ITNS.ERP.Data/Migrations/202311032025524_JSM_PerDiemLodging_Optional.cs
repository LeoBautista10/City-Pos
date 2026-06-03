namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PerDiemLodging_Optional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PerDiemFormat", "PerDiemLodging", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PerDiemFormat", "PerDiemLodging", c => c.Int(nullable: false));
        }
    }
}
