namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCashRequests_add_status : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequests", "RequestsStatus", c => c.Int(nullable: false,defaultValue:1));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PettyCashRequests", "RequestsStatus");
        }
    }
}
