namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogoXCompany : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "LogoUrl", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_Company", "ColorPDF", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Company", "ColorPDF");
            DropColumn("dbo.Tb_Cat_Company", "LogoUrl");
        }
    }
}
