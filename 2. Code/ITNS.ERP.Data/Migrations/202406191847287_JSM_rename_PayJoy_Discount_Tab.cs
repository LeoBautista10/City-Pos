namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_rename_PayJoy_Discount_Tab : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_Hitch", newName: "Tb_Cat_PayJoy_Discount_Tab");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Cat_PayJoy_Discount_Tab", newName: "Tb_Cat_Hitch");
        }
    }
}
