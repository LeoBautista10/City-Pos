namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class change_name_tb_cat_indicators_to_tb_sys_indicators : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_Indicators", newName: "Tb_Sys_Indicators");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Sys_Indicators", newName: "Tb_Cat_Indicators");
        }
    }
}
