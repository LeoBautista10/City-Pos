namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ITEM_ADD_ExpirationDays : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "ExpirationDays", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Article", "ExpirationDays");
        }
    }
}
