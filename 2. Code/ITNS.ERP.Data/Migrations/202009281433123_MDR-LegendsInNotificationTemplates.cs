namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRLegendsInNotificationTemplates : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_NotificationTemplate", "SpanishLegend", c => c.String(maxLength: 100));
            AddColumn("dbo.Tb_Admin_NotificationTemplate", "EnglishLegend", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Admin_NotificationTemplate", "EnglishLegend");
            DropColumn("dbo.Tb_Admin_NotificationTemplate", "SpanishLegend");
        }
    }
}
