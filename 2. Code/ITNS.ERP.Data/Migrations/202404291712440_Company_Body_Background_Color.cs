namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Company_Body_Background_Color : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "BodyBackgroundColor", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Company", "BodyBackgroundColor");
        }
    }
}
