namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Observation_Add_Roles : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_Role", "Observation", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Admin_Role", "Observation");
        }
    }
}
