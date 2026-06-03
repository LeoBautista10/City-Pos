namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Reception_Draft : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_Reception", "Draft", c => c.Boolean(nullable: false, defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_Reception", "Draft");
        }
    }
}
