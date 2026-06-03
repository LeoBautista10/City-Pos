namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BK_Autorization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Transaction", "UserAuthorizationId_Fk", c => c.Int());
            AddColumn("dbo.Tb_Bk_Transaction", "CommentsAuthorization", c => c.String());
            AddColumn("dbo.Tb_Bk_Transaction", "DateAuthorization", c => c.DateTime());
            CreateIndex("dbo.Tb_Bk_Transaction", "UserAuthorizationId_Fk");
            AddForeignKey("dbo.Tb_Bk_Transaction", "UserAuthorizationId_Fk", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Bk_Transaction", "UserAuthorizationId_Fk", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Bk_Transaction", new[] { "UserAuthorizationId_Fk" });
            DropColumn("dbo.Tb_Bk_Transaction", "DateAuthorization");
            DropColumn("dbo.Tb_Bk_Transaction", "CommentsAuthorization");
            DropColumn("dbo.Tb_Bk_Transaction", "UserAuthorizationId_Fk");
        }
    }
}
