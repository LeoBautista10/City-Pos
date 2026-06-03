namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LockedCellPhone : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_User", "LockedCellPhone", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Admin_User", "LockedCellPhone");
        }
    }
}
