namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PikingKit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PiL_PickingListItem", "Kit", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PiL_PickingListItem", "Cat_ArticleKitItemId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PiL_PickingListItem", "Cat_ArticleKitItemId_FK");
            AddForeignKey("dbo.Tb_PiL_PickingListItem", "Cat_ArticleKitItemId_FK", "dbo.Tb_Cat_Article", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingListItem", "Cat_ArticleKitItemId_FK", "dbo.Tb_Cat_Article");
            DropIndex("dbo.Tb_PiL_PickingListItem", new[] { "Cat_ArticleKitItemId_FK" });
            DropColumn("dbo.Tb_PiL_PickingListItem", "Cat_ArticleKitItemId_FK");
            DropColumn("dbo.Tb_PiL_PickingListItem", "Kit");
        }
    }
}
