namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Ecommerce_Cat_ArticleDescriptionMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Ecommerce_Cat_Article", "Description", c => c.String(maxLength: 1500));
            AlterColumn("dbo.Tb_Ecommerce_Cat_Article", "DescriptionUS", c => c.String(maxLength: 1500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Ecommerce_Cat_Article", "DescriptionUS", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Ecommerce_Cat_Article", "Description", c => c.String(maxLength: 300));
        }
    }
}
