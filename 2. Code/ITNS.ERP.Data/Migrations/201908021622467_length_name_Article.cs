namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class length_name_Article : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Article", "Name", c => c.String(nullable: false, maxLength: 200));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Article", "Name", c => c.String(nullable: false, maxLength: 600));
        }
    }
}
