namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_rename_tb_Managers : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_Responsible_Fixed_Assets", newName: "Tb_Cat_FixedAssets_Managers");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Cat_FixedAssets_Managers", newName: "Tb_Cat_Responsible_Fixed_Assets");
        }
    }
}
