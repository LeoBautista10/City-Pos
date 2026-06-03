namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Comments_receptionManifiesto : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_Reception", "Comments", c => c.String(maxLength: 350));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_Reception", "Comments");
        }
    }
}
