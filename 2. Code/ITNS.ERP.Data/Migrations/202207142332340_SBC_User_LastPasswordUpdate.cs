namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_User_LastPasswordUpdate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_User", "LastPasswordUpdate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Admin_User", "LastPasswordUpdate");
        }
    }
}
