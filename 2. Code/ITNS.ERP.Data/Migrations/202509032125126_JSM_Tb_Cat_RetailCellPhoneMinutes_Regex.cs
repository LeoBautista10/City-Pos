namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_Cat_RetailCellPhoneMinutes_Regex : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "Regex", c => c.String(maxLength: 255));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailCellPhoneMinutes", "Regex");
        }
    }
}
