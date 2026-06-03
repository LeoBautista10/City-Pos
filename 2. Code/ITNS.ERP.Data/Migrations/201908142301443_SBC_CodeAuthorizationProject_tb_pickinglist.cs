namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CodeAuthorizationProject_tb_pickinglist : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingList", "CodeAuthorizationProject", c => c.String(maxLength: 15));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PiL_PickingList", "CodeAuthorizationProject");
        }
    }
}
