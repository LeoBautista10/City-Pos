namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Company_Colors_Length_Changed : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Company", "HeaderBackGroundColor", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cat_Company", "OptionsBackGroundColor", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cat_Company", "HomeIconSectionBackGroundColor", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cat_Company", "HomeIconForeColor", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cat_Company", "BodyBackgroundColor", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Company", "BodyBackgroundColor", c => c.String());
            AlterColumn("dbo.Tb_Cat_Company", "HomeIconForeColor", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Company", "HomeIconSectionBackGroundColor", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Company", "OptionsBackGroundColor", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Company", "HeaderBackGroundColor", c => c.String(maxLength: 10));
        }
    }
}
