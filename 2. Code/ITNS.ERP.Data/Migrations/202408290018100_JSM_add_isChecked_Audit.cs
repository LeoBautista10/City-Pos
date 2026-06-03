namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_add_isChecked_Audit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_Inventory", "IsCkecked", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Inv_Inventory", "IsCkecked");
        }
    }
}
