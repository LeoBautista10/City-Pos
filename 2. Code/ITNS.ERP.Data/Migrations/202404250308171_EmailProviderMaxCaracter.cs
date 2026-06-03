namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EmailProviderMaxCaracter : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Provider", "Email", c => c.String());
            AlterColumn("dbo.Tb_Cat_Provider", "EmailNotification", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Provider", "EmailNotification", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Cat_Provider", "Email", c => c.String(maxLength: 120));
        }
    }
}
