namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_COlumnCAncel_Tb_re_reception : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_Reception", "Cancel", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_Reception", "Cancel");
        }
    }
}
