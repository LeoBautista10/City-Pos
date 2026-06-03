namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommerce_Cat_Article_Active : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Ecommerce_Cat_Article", "Active", c => c.Boolean(nullable: false,defaultValue:true));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Ecommerce_Cat_Article", "Active");
        }
    }
}
