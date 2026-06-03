namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_COLUMNS_MODIFIED_Tb_ExchangeRate_Historic : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_ExchangeRate_Historic", "Modified_User", c => c.Int());
            AddColumn("dbo.Tb_ExchangeRate_Historic", "Modified_Date", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_ExchangeRate_Historic", "Modified_Date");
            DropColumn("dbo.Tb_ExchangeRate_Historic", "Modified_User");
        }
    }
}
