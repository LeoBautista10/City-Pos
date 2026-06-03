namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Field_optional_PIS : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_PreInventory_Schedule", "Version", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_PreInventory_Schedule", "Version", c => c.Int(nullable: false));
        }
    }
}
