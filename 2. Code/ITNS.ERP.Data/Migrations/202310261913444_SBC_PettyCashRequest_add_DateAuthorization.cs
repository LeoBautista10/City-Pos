namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PettyCashRequest_add_DateAuthorization : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PettyCashRequests", "CommentsAuthorization", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_PettyCashRequests", "VoucherFileName", c => c.String());
            AddColumn("dbo.Tb_PettyCashRequests", "UserAuthorizationId_FK", c => c.Int());
            AddColumn("dbo.Tb_PettyCashRequests", "DateAuthorization", c => c.DateTime());
            CreateIndex("dbo.Tb_PettyCashRequests", "UserAuthorizationId_FK");
            AddForeignKey("dbo.Tb_PettyCashRequests", "UserAuthorizationId_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PettyCashRequests", "UserAuthorizationId_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PettyCashRequests", new[] { "UserAuthorizationId_FK" });
            DropColumn("dbo.Tb_PettyCashRequests", "DateAuthorization");
            DropColumn("dbo.Tb_PettyCashRequests", "UserAuthorizationId_FK");
            DropColumn("dbo.Tb_PettyCashRequests", "VoucherFileName");
            DropColumn("dbo.Tb_PettyCashRequests", "CommentsAuthorization");
        }
    }
}
