namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_fieldslog : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios_Log", "AverageTime", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sv_Folios_Log", "AverageTime");
        }
    }
}
