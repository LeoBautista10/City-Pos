namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_change_length_data_pacs : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_ConfigPacs", "UserName", c => c.String(nullable: false, maxLength: 250));
            AlterColumn("dbo.Tb_Cat_ConfigPacs", "Password", c => c.String(nullable: false, maxLength: 250));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_ConfigPacs", "Password", c => c.String(nullable: false, maxLength: 30));
            AlterColumn("dbo.Tb_Cat_ConfigPacs", "UserName", c => c.String(nullable: false, maxLength: 20));
        }
    }
}
