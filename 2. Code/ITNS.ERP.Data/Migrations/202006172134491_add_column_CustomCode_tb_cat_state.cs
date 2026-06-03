namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_column_CustomCode_tb_cat_state : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_State", "CustomCode", c => c.String(nullable: false, maxLength: 5));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_State", "CustomCode");
        }
    }
}
