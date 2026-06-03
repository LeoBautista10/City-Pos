namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_article_add_column_numberdays : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Article", "NumberDays", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Article", "NumberDays");
        }
    }
}
