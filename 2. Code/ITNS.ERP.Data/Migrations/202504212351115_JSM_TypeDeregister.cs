namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_TypeDeregister : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "TypeDeregister", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Assets", "TypeDeregister");
        }
    }
}
