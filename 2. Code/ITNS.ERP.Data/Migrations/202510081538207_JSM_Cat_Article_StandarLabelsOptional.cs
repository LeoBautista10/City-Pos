namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Cat_Article_StandarLabelsOptional : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "StandarLabels", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Article", "StandarLabels");
        }
    }
}
