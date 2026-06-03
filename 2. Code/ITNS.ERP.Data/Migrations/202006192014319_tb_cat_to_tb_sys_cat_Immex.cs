namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_cat_to_tb_sys_cat_Immex : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_CustomerImmex", newName: "Tb_Sys_Sat_CustomsRegime");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Sys_Sat_CustomsRegime", newName: "Tb_Cat_CustomerImmex");
        }
    }
}
